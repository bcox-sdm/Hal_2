using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Xml.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;
using System.Text;

using Google.Protobuf;
using Google.Protobuf.Reflection;

using NetMQ;
using NetMQ.Sockets;

using Common;
using Common.Events;
using Common.GatedEvents;

namespace Device_Comms_NetMQ
{
    public class CommsNetMQ
    {
        public enum ErrorCodes
        {
            PlaceHolder = 33000,
            CouldNotInitialize = 33003,
            UnknownTransmitException = 33005,
        }

        public virtual string Name { get { return Assembly.GetAssembly(this.GetType()).GetName().Name + " "; } }

        public event ErrorEventHandler ErrorEvent;

        private readonly BlockingCollection<BaseMessage> MessageQueue = new BlockingCollection<BaseMessage>();

        public Dictionary<string, int> EventArgsIdxList { get; set; }

        public delegate IMessage EventArgsParser(byte[] data);
        public EventArgsParser[] EventArgsParsers;
        public GatedEventBase[] EventsList;

        private IDescribe Model;
        private log4net.ILog log;

        private Thread ReceiveThread;
        private Thread TransmitThread;

        private bool Operating;

        public CommsNetMQ(IDescribe Model, Type MessageIdEnum, FileDescriptor ProtbufMessageFileDescriptor)
        {
            this.Model = Model;
            log = Model.log;

            CreateEventArgsList(MessageIdEnum, ProtbufMessageFileDescriptor);

            var d = new DoubleArgs() { D = 5.0, EventId = 8 };
            System.Diagnostics.Debug.WriteLine($"{d.ArgsId}, D={d.D}, EventID: {d.EventId}");
            byte[] data = ((IMessage)d).ToByteArray();
            dynamic Args= EventArgsParsers[(int)EventArgsIDs.DoubleArgsId](data);
            System.Diagnostics.Debug.WriteLine($"{Args.ArgsId}, D={Args.D}, EventID: {Args.EventId}");
        }

        private void CreateEventArgsList(Type EventArgsEnum, FileDescriptor ProtbufMessageFileDescriptor)
        {
            string MsgIdStr;
            int MaxEventArgsIdx = 0;

            foreach (int value in Enum.GetValues(EventArgsEnum))
            {
                if (value > MaxEventArgsIdx)
                    MaxEventArgsIdx = value;
            }

            EventArgsIdxList = new Dictionary<string, int>();
            EventArgsParsers = new EventArgsParser[MaxEventArgsIdx + 1];
            try
            {
                foreach (EventArgsIDs MsgId in Enum.GetValues(EventArgsEnum))
                {
                    MsgIdStr = MsgId.ToString();
                    string MsgStr = MsgIdStr.Substring(0, MsgIdStr.Length - 2);
                    MessageDescriptor MsgDesc = ProtbufMessageFileDescriptor.FindTypeByName<MessageDescriptor>(MsgStr);
                    if (MsgDesc != null)
                    {
                        int idx = (int) MsgId;
                        EventArgsIdxList.Add(MsgStr, idx);
                        EventArgsParser ThisFunc = MsgDesc.Parser.ParseFrom;
                        EventArgsParsers[idx] = ThisFunc;
                    }
                    else if (!String.Equals(MsgIdStr, "UndefinedId"))
                    {
                        string errMsg = "ERROR: No protobuf message defined for " + MsgIdStr;
                        log.Error(errMsg);
                        System.Diagnostics.Debug.WriteLine(errMsg);
                    }
                }
            }
            catch (Exception e)
            {
                log.Error("CreateEventArgsList, Unexpected exception: " + e);
                //RaiseErrorEvent(new ErrorEventArgs(MachineStates.Fault, "", (uint)ErrorCodes.CouldNotInitialize,
                //                                   Resource.ResourceManager.GetString(ErrorCodes.CouldNotInitialize.ToString())));
            }
        }

        public void SetupOneToMany(string PullEndpoint, string PublisherEndpoint)
        {
            var ReceiveSocket = new PullSocket(PullEndpoint);

            var TransmitSocket = new PublisherSocket();
            TransmitSocket.Bind(PublisherEndpoint);

            StartUpThreads(ReceiveSocket, TransmitSocket);
        }

        public void SetupManyToOne(string PushEndpoint, string SubscriberEndpoint)
        {
            var ReceiveSocket = new SubscriberSocket();
            ReceiveSocket.Connect(SubscriberEndpoint);
            ReceiveSocket.Subscribe(string.Empty);

            var TransmitSocket = new PushSocket(PushEndpoint);

            StartUpThreads(ReceiveSocket, TransmitSocket);
        }

        private void StartUpThreads(NetMQSocket ReceiveSocket, NetMQSocket TransmitSocket)
        {
            Operating = true;
            ReceiveThread = new Thread(() => CommsReceive(ReceiveSocket));
            ReceiveThread.Name = "CommsNetMQReceive";
            ReceiveThread.Start();

            TransmitThread = new Thread(() => CommsTransmit(TransmitSocket));
            TransmitThread.Name = "CommsNetMQTransmit";
            TransmitThread.Start();
        }

        private const byte RawTag = 8;

        private void CommsReceive(NetMQSocket Receiver)
        {
            byte[] data;
            TimeSpan Timeout = new TimeSpan(0, 0, 0, 1);

            while (Operating)
            {
                if (Receiver.TryReceiveFrameBytes(Timeout, out data))
                {
                    try
                    {
                        if (data[0] != RawTag)
                            throw new Exception("NetMQMessage missing RawTag: " + HexByteString(data));

                        //T ThisId = (T)data[1];
                        //netMqSocketEventArgs.Socket.SendFrame(string.Format("Request received for [{0}]", ThisId));
                        int idx = data[1];
                        dynamic Args = EventArgsParsers[idx](data);
                        if (Args == null)
                            throw new Exception("Unrecognized message: " + HexByteString(data));
                        if (Args.Log)
                            CommonEvents.DebugLog(Model, "NetMQ Message:" + Args.Describe());
                        if (Args.Process(Model))
                            CommonEvents.Processor.AddTask(new TaskEvent(Model, EventsList[Args.EventId], Args));
                    }
                    catch (Exception e)
                    {
                        log.Error("Received message, Exception " + e.Message);
                    }
                }
            }
        }

        private void CommsTransmit(NetMQSocket Transmitter)
        {
            try
            {
                while (true)
                {
                    BaseMessage Message = MessageQueue.Take();

                    if (Message != null)
                    {
                        try
                        {
                            byte[] test = ((IMessage)Message).ToByteArray();
                            //log.Debug("Sending msg: " + Message.LogString());
                            Transmitter.SendFrame(((IMessage)Message).ToByteArray());
                        }
                        catch (Exception e)
                        {
                            log.Error("Error Sending msg: " + e.Message);
                            Console.WriteLine(e);
                            throw;
                        }
                    }
                }
            }
            catch (InvalidOperationException)
            {
                log.Debug("Terminating CommsNetMq Transmit thread");
            }
            catch (Exception e)
            {
                log.Error("CommsNetMQ unknown Exception: " + e);
                RaiseErrorEvent(new ErrorEventArgs(MachineStates.Fault, "", (uint)ErrorCodes.UnknownTransmitException, 
                                                   Resource.ResourceManager.GetString(ErrorCodes.UnknownTransmitException.ToString())));
            }
        }

        public static string HexByteString(byte[] data)
        {
            string s = "";
            for (int i = 0; i < data.Length; i++)
            {
                s += " " + data[i].ToString("X2");
            }
            return s;
        }

        public void QueueMessage(BaseMessage Msg)
        {
            if (Msg == null)
            {
                return;
            }

            MessageQueue.Add(Msg);
        }

        public void RaiseErrorEvent(ErrorEventArgs Args)
        {
            Args.Device = Name;
            if (ErrorEvent == null)
                throw new Exception("No subscribers for error " + Args.Describe() + " in " + Name);
            else
                ErrorEvent(Args);
        }

        #region IDisposable

        bool Disposed = false;

        public virtual void Dispose()
        {
            if (!Disposed)
            {
                if (MessageQueue != null)
                    MessageQueue.CompleteAdding();
                Operating = false;
                ReceiveThread.Join();
                TransmitThread.Join();
                Disposed = true;
            }
        }

        #endregion
    }
}
