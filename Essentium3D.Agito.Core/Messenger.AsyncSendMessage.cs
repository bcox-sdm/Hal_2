using AAComm;
using AAComm.Services;
using AAComm.Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    public partial class Messenger
    {
        /// <summary>
        /// Asynchronous message to Agito Controller
        /// </summary>
        /// <param name="function"> Event Handler Function </param>
        /// <param name="message"> Agito CAN command</param>
        /// <param name="messageType"> Agito message type </param>
        /// <param name="showInConsole"> debug message logging </param>
        public void SendMessage(Action<object, AACommEventArgs> function, string message, MessageType messageType = MessageType.Regular)
        {
            EventHandler<AACommEventArgs> eventHandler = new EventHandler<AACommEventArgs>(function);
            var _aaComMessage = new AACommMessage(eventHandler += GenericCallBack, message, messageType);
            CommAPI.Send(_aaComMessage);
        }


        /// <summary>
        /// Asynchronous message to Agito Controller 
        /// </summary>
        /// <param name="message"> Contains message type </param>
        public void SendMessage(Message message)
        {
            AACommMessage aaCommMessage = null;

            if (message.Action != null)
            {
                EventHandler<AACommEventArgs> eventHandler = new EventHandler<AACommEventArgs>(message.Action);
                eventHandler += GenericCallBack;
                aaCommMessage = new AACommMessage(eventHandler, message.Body, message.MessageType);
            }
            else
                aaCommMessage = new AACommMessage(GenericCallBack, message.Body, message.MessageType);

            CommAPI.Send(aaCommMessage);
        }

        /// <summary>
        /// Default Callback for all Async Send Message 
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void GenericCallBack(object arg1, AACommEventArgs arg2)
        {
            HandleResponse(arg2);
        }

        /// <summary>
        /// Displays the messege information when there is an error response
        /// </summary>
        /// <param name="response"></param>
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

                Debug.WriteLine(sb);
                //throw new Exception(sb.ToString());
            }
        }

    }
}
