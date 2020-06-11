using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.Core
{
    public partial class Messenger
    {

        /// <summary>
        /// Default Callback for all Async Send Message 
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="reply"></param>
        private void ErrorHandlerCallBack(object arg1, AACommEventArgs reply)
        {
            if (reply.IsBoot)
            {
                throw new AgitoException("Controller is BOOT mode, Please Contact Service");
            }
            if (reply.IsError)
            {
                string error = ControllerErrorInterpreter.Instance.GetFormattedErrorText(reply, CommAPI.MessagesContainer);
                throw new AgitoException(error);
            }
            //HandleResponse(arg2);
        }

        /// <summary>
        /// Fired when a Reset Message is handled
        /// </summary>
        /// <param name="resetStatus"></param>
        private void CommAPI_OnResetProgress(bool resetStatus)
        {
            if(resetStatus)
                Logger.WriteLine($"Controller {this.IpAddress}  Reseting");
            else
                Logger.WriteLine($"Controller {this.IpAddress}  Reset Done");

        }

        /// <summary>
        /// TBD, this method will be used a a subscription from pushed messages from the controller
        /// </summary>
        /// <param name="obj"></param>
        private void CommAPI_OnPushMessageReceived(string obj)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Indicates a general communications error occurred due to some problem
        /// </summary>
        /// <param name="obj"></param>
        private void CommAPI_OnCommsError(string obj)
        {
            throw new AgitoException(obj);
        }


    }
}
