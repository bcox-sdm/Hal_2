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
        public bool IsConnected { get { return CommAPI.IsConnected; } }
        public string IpAddress { get; set; }
        public CommAPI CommAPI { get; }

        public string PropertiesConfigurationFile { get; set; }
        public int AACommControllerType { get; set; }

        private const bool _showAllStat = false;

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

        internal ControllerIdentityContainer IdentityContainer { get { return CommAPI.IdentityContainer; } }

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
        public string StartServer(string path)
        {
            return CommAPI.StartAACommServer(path);
        }
        public void Disconnect()
        {
            CommAPI.Disconnect();
            //CommAPI.CloseAACommServer(true);
            //Console.WriteLine(CommAPI.MessagesContainer);
        }
        public void CloserServer()
        {
            CommAPI.CloseAACommServer();
        }

        public void SendMessage(string message, MessageType messageType = MessageType.Regular, bool showInConsole = true)
        {
            try
            {
                //if (showInConsole)
                //    DisplayMessageInConsole(message);

                CommAPI.Send(new AACommMessage(GenericCallBack, message, messageType));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

        }

        public void SendMessage(Action<object, AACommEventArgs> function, string message, MessageType messageType = MessageType.Regular, bool showInConsole = true)
        {
            try
            {

                //if (showInConsole)
                //    DisplayMessageInConsole(message);
                EventHandler<AACommEventArgs> eventHandler = new EventHandler<AACommEventArgs>(function);
                var _aaComMessage = new AACommMessage(eventHandler += GenericCallBack, message, messageType);
                CommAPI.Send(_aaComMessage);
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
            }

        }

        public void SendMessage(Message message)
        {
            try
            {
                EventHandler<AACommEventArgs> eventHandler = null;
                AACommMessage aaCommMessage = null;

                //if(message.ShowInConsole == true)
                //{
                //    DisplayMessageInConsole(message.Body);
                //}

                if (message.Action != null)
                {
                    eventHandler = new EventHandler<AACommEventArgs>(message.Action);
                    eventHandler += GenericCallBack;
                    aaCommMessage = new AACommMessage(eventHandler, message.Body, message.MessageType);
                }
                else
                {
                    aaCommMessage = new AACommMessage(GenericCallBack, message.Body, message.MessageType);
                }
                if (aaCommMessage != null)
                {
                    CommAPI.Send(aaCommMessage);
                }
                else
                {
                    throw new Exception("AACommMessage was null");
                }

            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

        private void GenericCallBack(object arg1, AACommEventArgs arg2)
        {
            HandleResponse(arg2);



            //if (arg2.MsgReceived.Length > 150)
            //{
            //    //if (_showAllStat)
            //        //Console.WriteLine($"{DateTime.Now} - Controller: { IpAddress} Message: {arg2.MsgSent} \n Received: {arg2.MsgReceived.Substring(0, 30)}...");
            //}
            //else
            //{
            //    //Console.WriteLine($"{DateTime.Now} - Controller: { IpAddress} Message: {arg2.MsgSent} \n Received: {arg2.MsgReceived}");
            //}

        }

        private static void HandleResponse(AACommEventArgs response)
        {
            if (response.IsError)
            {
                int code = ControllerErrorInterpreter.Instance.GetErrorCodeFromErrorString(response.MsgReceived);
                StringBuilder description = new StringBuilder();
                if (code != 0)
                {
                    description.AppendLine( ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(code));
                }
                else
                {
                    var erros = response.MsgReceived.Split('>').ToList();
                    foreach (var errorCode in erros)
                    {
                        description.AppendLine(ControllerErrorInterpreter.Instance.GetErrorDescriptionByCode(Convert.ToInt32(errorCode.Substring(3, errorCode.Length - 1))));
                    }

                }

                string error = $"\n Error in message {response.MsgSent}\n Response {response.MsgReceived}\n Error Code: {code}\n Descripton: {description}\n";
                Console.WriteLine(error);
                throw new Exception(error);
            }
        }

        //private void DisplayMessageInConsole(string message)
        //{
        //    if (message.Substring(0, 4) == "AAll")
        //    {
        //        if (_showAllStat)
        //        {
        //            Console.WriteLine($"{DateTime.Now} - Controllador: { IpAddress  }, SendMessage: { message} ");
        //        }
        //    }
        //    else
        //        Console.WriteLine($"{DateTime.Now} - Controllador: { IpAddress  }, SendMessage: { message} ");
        //}
    }
}
