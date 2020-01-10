using AAComm;
using AAComm.Services;
using AAComm.Shared;
using System;
using System.Linq;
using System.Threading;

namespace Essentium3D.Agito.Wrapper.Control
{
    public class Messenger
    {
        private readonly int _type;
        private const bool _showAllStat = false;
        public Messenger(int type, string ipAddress)
        {
            CommAPI = new CommAPI();
            IpAddress = ipAddress;
            _type = type;
        }

        internal ControllerIdentityContainer IdentityContainer { get { return CommAPI.IdentityContainer; } }
        internal bool IsConnected { get { return CommAPI.IsConnected; } }
        public string IpAddress { get; }
        public CommAPI CommAPI { get; }
        internal ConnectResult Connect(string connectionName, bool forceAboutData)
        {
            var _segments = IpAddress.Split('.').ToList();
            return CommAPI.Connect(new ConnectionData
            {
                ControllerType = _type,
                CommChannelType = ChannelType.Ethernet,
                ET_IP_1 = Convert.ToInt32(_segments.ElementAt(0)),
                ET_IP_2 = Convert.ToInt32(_segments.ElementAt(1)),
                ET_IP_3 = Convert.ToInt32(_segments.ElementAt(2)),
                ET_IP_4 = Convert.ToInt32(_segments.ElementAt(3)),
                Name = connectionName
            }, forceAboutData);
        }
        public string StartServer(string path)
        {
            return CommAPI.StartAACommServer(path);
        }
        public void Disconnect()
        {
            CommAPI.Disconnect();
            CommAPI.CloseAACommServer(true);
            Console.WriteLine(CommAPI.MessagesContainer);
        }
        public void CloserServer()
        {
            CommAPI.CloseAACommServer();
        }

        public void SendMessage(string message, MessageType messageType = MessageType.Regular, bool showInConsole = true)
        {
            try
            {
                if (showInConsole)
                MessageToConsole(message);

                CommAPI.Send(new AACommMessage(GenericCallBack, message, messageType));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

        }

        private void MessageToConsole(string message)
        {
            if (message.Substring(0, 4) == "AAll")
            {
                if (_showAllStat)
                {
                    Console.WriteLine($"{DateTime.Now} - Controllador: { IpAddress  }, SendMessage: { message} ");
                }
            }
            else
                Console.WriteLine($"{DateTime.Now} - Controllador: { IpAddress  }, SendMessage: { message} ");
        }

        public void SendMessage(Action<object, AACommEventArgs> function, string message, MessageType messageType = MessageType.Regular, bool showInConsole= true)
        {
            try
            {

                if (showInConsole)
                    MessageToConsole(message);
                EventHandler<AACommEventArgs> eventHandler = new EventHandler<AACommEventArgs>(function);
                var _aaComMessage = new AACommMessage(eventHandler += GenericCallBack, message, messageType);
                CommAPI.Send(_aaComMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

        }

        private void GenericCallBack(object arg1, AACommEventArgs arg2)
        {
            if (!arg2.IsError)
            {
                if (arg2.MsgReceived.Length > 100)
                {
                    if (_showAllStat)
                        Console.WriteLine($"{DateTime.Now} - {arg2.MsgSent} is {arg2.MsgReceived.Substring(0, 20)}...");
                }

                else
                    Console.WriteLine($"{DateTime.Now} - {arg2.MsgSent} is {arg2.MsgReceived}");
            }
            else
            {
                ErrorIntercepto(arg2);
            }
        }


        private static void ErrorIntercepto(AACommEventArgs response)
        {
            if (response.IsError)
            {
                int errorCode = ControllerErrorInterpreter.Instance.GetErrorCodeFromErrorString(response.MsgReceived);
                string errorDescription = ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(errorCode);
                string error = $"\n Error in message {response.MsgSent}\n Response {response.MsgReceived}\n Error Code: {errorCode}\n Descripton: {errorDescription}\n";
                Console.WriteLine(error);
                throw new Exception(error);
            }
        }

    }
}
