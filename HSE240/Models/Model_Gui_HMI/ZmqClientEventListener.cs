using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

using Google.Protobuf;
using Google.Protobuf.Reflection;

using NetMQ;
using NetMQ.Sockets;

using Common;
using Common.Events;
using Common.GatedEvents;

namespace VulcanGUI.ClientComms
{
    public class ZmqClientEventListener : IDisposable
    {
        private bool _disposed;

        private string RequesterEndpoint;
        private string SubscriberEndpoint;

        private readonly NetMQPoller _poller;
        private readonly SubscriberSocket _subscriber;
        private readonly RequestSocket _requester;

        private readonly CancellationTokenSource _listenerCancellationTokenSource = new CancellationTokenSource();
        private Task _listenerTask;

        //readonly ConcurrentQueue<BaseMessage> _messageQueue = new ConcurrentQueue<BaseMessage>();
        readonly BlockingCollection<BaseMessage> _messageQueue = new BlockingCollection<BaseMessage>();

        private IDescribe Model;

        private const byte RawTag = 8;

        public delegate IMessage MessageProcessDelegate(byte[] data);

        public MessageProcessDelegate[] Processors;

        public Dictionary<string, Type> MsgTypes;

        public readonly log4net.ILog log;

        public ZmqClientEventListener(IDescribe Model, Type MessageIdEnum, FileDescriptor Desc)
        {
            this.Model = Model;
            log = Model.log;
            _poller = new NetMQPoller();

            _subscriber = new SubscriberSocket();
            _requester = new RequestSocket();

            MsgTypes = new Dictionary<string, Type>();
            InitializeProcessorFunctions(MessageIdEnum, Desc);
        }

        ~ZmqClientEventListener()
        {
            Dispose(false);
        }        

        #region IDisposable

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    _listenerCancellationTokenSource.Cancel();
                    if (_poller.IsRunning)
                    {
                        _poller.Stop();

                        _subscriber.Unbind(SubscriberEndpoint);
                        _subscriber.Close();

                        _requester.Unbind(RequesterEndpoint);
                        _requester.Close();
                    }
                    _poller.Dispose();
                    _subscriber.Dispose();
                    _requester.Dispose();
                }

                if (_listenerTask != null)
                {
                    _listenerTask.Wait(2000);
                    _listenerTask.Dispose();
                }

                _disposed = true;
            }
        }

        public void Dispose()
        {
            Dispose(true);
             GC.SuppressFinalize(this);
        }

        #endregion

        public void Listen(string RequesterEndpoint, string SubscriberEndpoint)
        {
            this.RequesterEndpoint = RequesterEndpoint;
            this.SubscriberEndpoint = SubscriberEndpoint;
            _listenerTask = Task.Factory.StartNew(() => { Listen(_listenerCancellationTokenSource.Token); }, _listenerCancellationTokenSource.Token);
        }
            
        private void Listen(CancellationToken listenerCancellationToken)
        {
            log.Debug("Response Socket bound to \"{0}\"");

            _requester.Connect(RequesterEndpoint);
            _subscriber.Connect(SubscriberEndpoint);
            _subscriber.Subscribe(string.Empty);

            _poller.Add(_requester);
            _poller.Add(_subscriber);

            _subscriber.ReceiveReady += (sender, netMqSocketEventArgs) =>
            {
                byte[] data = netMqSocketEventArgs.Socket.ReceiveFrameBytes();
                log.Debug("Msg received: " + data[1]);
                Decode(data);
            };

            _requester.SendReady += (sender, args) =>
                                    {
                                        int timeout = 50;

                                        try
                                        {
                                            BaseMessage Message;
                                            bool result = _messageQueue.TryTake(out Message, timeout);

                                            if (Message != null)
                                            {
                                                byte[] test = ((IMessage) Message).ToByteArray();
                                                log.Debug("Sending msg: "+Message.ToString());
                                                _requester.SendFrame(((IMessage)Message).ToByteArray());
                                            }
                                        }
                                        catch (InvalidOperationException ioe)
                                        {
                                           log.Debug("_messageQueue.TryTake exception: " + ioe.ToString());
                                        }
                                        catch (Exception ex)
                                        {
                                            log.Debug("_messageQueue.TryTake exception: " + ex.ToString());
                                        }
                                    };

            _requester.ReceiveReady += (sender, args) =>
                                    {
                                        string test = _requester.ReceiveFrameString();
                                    };

            _poller.Run();
        }

        public void Decode(byte[] data)
        {
            try
            {
                if (data[0] != RawTag)
                    throw new Exception("NetMQMessage missing RawTag: " + HexByteString(data));

                int idx = data[1];
                BaseMessage Msg = Processors[idx](data) as BaseMessage;
                if (Msg == null)
                    throw new Exception("Unrecognized message: " + HexByteString(data));
                if (Msg.Log)
                    log.Debug("NetMQ Message:" + Msg.ToString());
                Msg.Process(Model);
            }
            catch (Exception e)
            {
                log.Debug("Received message, Exception " + e.Message);
            }
        }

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
                        log.Debug(errMsg);
                        System.Diagnostics.Debug.WriteLine(errMsg);
                    }
                }
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        //public virtual void Process()
        //{

        //}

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

            _messageQueue.Add(Msg);
        }
    }
}