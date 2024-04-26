using Common;
using Common.Events;
using Common.GatedEvents;
using Google.Protobuf;
using NetMQ;
using NetMQ.Sockets;
using System;
using System.Collections.Concurrent;
using System.Threading;

namespace Device_Comms_NetMQ
{
    public class CommsNetMQ : DeviceBase
    {
        public enum ErrorCodes
        {
            PlaceHolder = 33000,
            CouldNotInitialize = 33003,
            UnknownTransmitException = 33005,
        }

        public delegate void ProcessFunc(EventsMsg Msg);

        //public Dictionary<string, Type> MsgTypes { get; set; }

        public const bool LogCommsNetMQTraffic = false;

        public event Common.Events.ErrorEventHandler ErrorEvent;

        public BlockingCollection<EventsMsg> MessageQueue;

        public delegate IMessage MessageProcessDelegate(byte[] data);

        private IDescribe Model;

        private Thread ReceiveThread;
        private Thread TransmitThread;
        private MessageProcessDelegate[] Processors;

        private ProcessFunc Process;     

        private bool Operating;

        public CommsNetMQ(IDescribe Model, ProcessFunc Process, BlockingCollection<EventsMsg> MessageQueue)
        {
            this.Model = Model;
            this.Process = Process;
            this.MessageQueue = MessageQueue;

            //InitializeProcessorFunctions(MessageIdEnum, Desc);
        }

        /// <summary>
        /// Setup for Machine Side (Server)
        /// 
        /// The machine controller is a server in that it fields requests from one or more "watchers" or guis.
        /// Requests are received on the PullEndpoint.  
        /// Current status is broadcast to all subscribers ("watchers" or guis) on the PublisherEndpoint
        /// </summary>
        /// <param name="PullEndpoint">EndPoint to receive requests from Client</param>
        /// <param name="PublisherEndpoint">EndPoint to publish status</param>
        public void SetupMachineSide(string PullEndpoint, string PublisherEndpoint)
        {
            var ReceiveSocket = new PullSocket(PullEndpoint);

            var TransmitSocket = new PublisherSocket();
            TransmitSocket.Bind(PublisherEndpoint);

            StartUpThreads(ReceiveSocket, TransmitSocket);
        }

        /// <summary>
        /// Setup for GUI Side (client)
        /// 
        /// The gui is a client that sends requests to the machine controller
        /// Requests are sent on the PushEndpoint.  
        /// Current status is received from the machine controller on the SubscriberEndpoint
        /// </summary>
        /// <param name="PushEndpoint">EndPoint to send requests</param>
        /// <param name="SubscriberEndpoint">EndPoint to receive status</param>
        public void SetupGuiSide(string PushEndpoint, string SubscriberEndpoint)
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
        private byte[] HelloMessage = new byte[] { 1, 2, 3, 3, 2, 1 };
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
                        {
                            bool IsHelloMessage = false;
                            if (data.Length == HelloMessage.Length)
                            {
                                for (int i = HelloMessage.Length - 1; i >= 0; i--)
                                {
                                    if (data[i] != HelloMessage[i])
                                        break;
                                    else if (i == 0)
                                    {
                                        ReadyToTransmit = true;
                                        IsHelloMessage = true;
                                    }
                                }
                            }
                            Logger.WriteDebug(IsHelloMessage ? "NetMQ, Received Hello Message" : $"NetMQ, Message missing RawTag, len:{data.Length}, Msg: {HexByteString(data)}");
                        }
                        else
                        {
                            //Logger.WriteDebug($"NetMQ, Raw data received, len:{data.Length}, Msg: {HexByteString(data)}");
                            EventsMsg Msg = EventsMsg.Parser.ParseFrom(data);
                            if (Msg == null)
                                Logger.WriteError("NetMQ, Unrecognized Rcv message: " + HexByteString(data));
                            else
                            {
                                if (LogCommsNetMQTraffic)
                                    CommonEvents.DebugLog(Model, $"{Model.Describe()} NetMQ Rcv Msg {Msg.ToString()}");
                                Process(Msg);
                                ReadyToTransmit = true;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Logger.WriteError("Received message, Exception " + e.Message);
                    }
                }
            }
        }

        private bool ReadyToTransmit = false;
        private void CommsTransmit(NetMQSocket Transmitter)
        {
            try
            {
                while (!ReadyToTransmit && Operating)
                {
                    Logger.WriteDebug($"NetMQ, Sending transmit frame");
                    Transmitter.SendFrame(HelloMessage);
                    Thread.Sleep(500);
                }

                while (Operating)
                {
                    EventsMsg Message = MessageQueue.Take();

                    if (Message != null)
                    {
                        try
                        {
                            byte[] test = ((IMessage)Message).ToByteArray();
                            if (LogCommsNetMQTraffic)
                                Logger.WriteDebug("NetMQ, xmit msg: " + Message.ToString());
                            var rawdata = ((IMessage)Message).ToByteArray();
                            //Logger.WriteDebug($"NetMQ, Raw data transmitted, len:{rawdata.Length}, Msg: {HexByteString(rawdata)}");
                            Transmitter.SendFrame(((IMessage)Message).ToByteArray());
                        }
                        catch (Exception e)
                        {
                            Logger.WriteError("NetMQ, Error Sending msg: " + e.Message);
                            Console.WriteLine(e);
                            throw;
                        }
                    }
                }
            }
            catch (InvalidOperationException)
            {
                Logger.WriteDebug("Terminating CommsNetMq Transmit thread");
            }
            catch (Exception e)
            {
                Logger.WriteError("CommsNetMQ unknown Exception: " + e);
                RaiseErrorEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.UnknownTransmitException, ModelNames.EventBridge, 
                                                 $"Unknown exception in transmit thread: {e.Message}"));
            }
        }

        /* This method not needed with current implementation, but keep in case statement in calling model takes too much time
         * 
        public void InitializeProcessorFunctions(Type E, FileDescriptor Desc)
        {
            int idx;
            string MsgIdStr;
            int MaxIdx = 0;

            foreach (int value in Enum.GetValues(E))
            {
                if (value > MaxIdx)
                    MaxIdx = value;
            }

            MsgTypes = new Dictionary<string, Type>();
            Processors = new MessageProcessDelegate[MaxIdx + 1];
            try
            {
                foreach (Enum MsgId in Enum.GetValues(E))
                {
                    MsgIdStr = MsgId.ToString();
                    string MsgStr = MsgIdStr.Substring(0, MsgIdStr.Length - 2);
                    MessageDescriptor MsgDesc = Desc.FindTypeByName<MessageDescriptor>(MsgStr);
                    if (MsgDesc != null)
                    {
                        MsgTypes.Add(MsgStr, MsgDesc.ClrType);
                        MessageProcessDelegate ThisFunc = MsgDesc.Parser.ParseFrom;
                        idx = Convert.ToInt32(MsgId);
                        Processors[idx] = ThisFunc;
                    }
                    else if (!String.Equals(MsgIdStr, "UndefinedId"))
                    {
                        string errMsg = "ERROR: InitializeProcessorFunctions ... MsgDesc null value at Processors[" + MsgId + "]";
                        Logger.WriteError(errMsg);
                        System.Diagnostics.Debug.WriteLine(errMsg);
                    }
                }
            }
            catch (Exception e)
            {
                Logger.WriteError("InitializeProcessorFunctions, Unexpected exception: " + e);
                RaiseErrorEvent(new ErrorEventArgs(MachineStates.Fault, "", (uint)ErrorCodes.CouldNotInitialize,
                                                   Resource.ResourceManager.GetString(ErrorCodes.CouldNotInitialize.ToString())));
            }
        }
        */

        public static string HexByteString(byte[] data)
        {
            string s = "";
            for (int i = 0; i < data.Length; i++)
            {
                s += " " + data[i].ToString("X2");
            }
            return s;
        }

        public void QueueMessage(EventsMsg Msg)
        {
            if (Msg == null)
            {
                return;
            }

            MessageQueue.Add(Msg);
        }

        public void RaiseErrorEvent(HseEventArgs Args)
        {
            if (ErrorEvent == null)
                throw new Exception("No subscribers for error " + Args.Describe() + " in " + this.GetType().Name);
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
                if (ReceiveThread != null)
                    ReceiveThread.Join();
                if (TransmitThread != null)
                    TransmitThread.Join();
                Disposed = true;
            }
        }

        #endregion
    }
}
