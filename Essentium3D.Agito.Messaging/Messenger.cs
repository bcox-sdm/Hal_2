using AAComm;
using AAComm.Services;
using AAComm.Shared;
using System;
using System.Linq;
using Essentium3D.Agito.Domain.Configuration;
using System.Text;

namespace Essentium3D.Agito.Messaging
{
    public partial class Messenger
    {

        /// <summary>
        /// TODO: move this messenger to its Agito folder so that we can have more than one Messaging services
        /// </summary>
        /// 
        public bool IsConnected => CommAPI.IsConnected;
        public string IpAddress { get; set; }
        public CommAPI CommAPI { get; }
        public bool IsServerRunning => CommAPI.IsAACommServerRunning;
        internal ControllerIdentityContainer IdentityContainer => CommAPI.IdentityContainer;
        public string PropertiesConfigurationFile { get; set; }
        public int AACommControllerType { get; set; }

        #region Contructors
        public Messenger()
        {
            CommAPI = new CommAPI();
        }

        public Messenger(int type, string ipAddress)
        {
            CommAPI = new CommAPI();
            IpAddress = ipAddress;
            AACommControllerType = type;
        }

        public Messenger(string configurationPropertiesFile)
        {
            PropertiesConfigurationFile = configurationPropertiesFile;
            SetParameters(configurationPropertiesFile);
            CommAPI = new CommAPI();
        }

        public Messenger(MessagingConfiguration configuration)
        {
            SetParameters(configuration);
            CommAPI = new CommAPI();
        }
        #endregion

        #region Concrete Methods

        public ConnectResult Connect(bool forceAboutData)
        {
            var _segments = IpAddress.Split('.').ToList();
            return CommAPI.Connect(new ConnectionData
            {
                ControllerType = AACommControllerType,
                CommChannelType = ChannelType.Ethernet,
                ET_IP_1 = Convert.ToInt32(_segments.ElementAt(0)),
                ET_IP_2 = Convert.ToInt32(_segments.ElementAt(1)),
                ET_IP_3 = Convert.ToInt32(_segments.ElementAt(2)),
                ET_IP_4 = Convert.ToInt32(_segments.ElementAt(3)),
                Name = IpAddress
            }, forceAboutData);
        }
        public string StartServer(string path) => CommAPI.StartAACommServer(path);
        public void Disconnect() => CommAPI.Disconnect();
        public void CloserServer() => CommAPI.CloseAACommServer();
        #endregion

        #region Asynch SendMessage 
        /// <summary>
        /// Asynchronous message to Agito Controller
        /// </summary>
        /// <param name="function"></param>
        /// <param name="message"></param>
        /// <param name="messageType"></param>
        /// <param name="showInConsole"></param>
        public void SendMessage(Action<object, AACommEventArgs> function, string message, MessageType messageType = MessageType.Regular, bool showInConsole = true)
        {
            EventHandler<AACommEventArgs> eventHandler = new EventHandler<AACommEventArgs>(function);
            var _aaComMessage = new AACommMessage(eventHandler += GenericCallBack, message, messageType);
            CommAPI.Send(_aaComMessage);
        }

        public void SendMessage(Message message)
        {
            AACommMessage aaCommMessage = null;

            if (message.Action != null)
            {
                EventHandler<AACommEventArgs>  eventHandler = new EventHandler<AACommEventArgs>(message.Action);
                eventHandler += GenericCallBack;
                aaCommMessage = new AACommMessage(eventHandler, message.Body, message.MessageType);
            }
            else
                aaCommMessage = new AACommMessage(GenericCallBack, message.Body, message.MessageType);

            CommAPI.Send(aaCommMessage);
        }

        private void GenericCallBack(object arg1, AACommEventArgs arg2)
        {
            HandleResponse(arg2);
        }

        private static void HandleResponse(AACommEventArgs response)
        {
            if (response.IsError)
            {
                StringBuilder sb = new StringBuilder();
                var erros = response.MsgReceived.Split('>').ToList();
                sb.AppendLine($"Message: {response.MsgSent}");
                sb.AppendLine($"Response: {response.MsgReceived}");
                foreach (var errorCode in erros.Distinct())
                {
                    var code = ControllerErrorInterpreter.Instance.GetErrorCodeFromErrorString(errorCode);
                    var description = ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(code);
                    sb.AppendLine($"-- Code: {errorCode}, Description: {description}");
                }

                Console.WriteLine(sb);
                throw new Exception(sb.ToString());
            }
        }


        #endregion

    }
}
