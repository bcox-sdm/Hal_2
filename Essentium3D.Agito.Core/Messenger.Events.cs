using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AAComm.Services;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Agito.ErrorHandler;

namespace Essentium3D.Agito.Domain
{
    public partial class Messenger
    {
        /// <summary>
        /// This Event is used to report that a message to Agito responded with IsError or IsBoot
        /// </summary>
        public event EventHandler<string> MessageErrorEvent;

        /// <summary>
        /// This is the trigger to invoke thge Agito Message Error Event
        /// </summary>
        /// <param name="error"></param>
        /// <param name="response"></param>
        /// <param name="e"></param>
        protected virtual void OnMessageErrorEvent(string error)
        {
            MessageErrorEvent?.Invoke(this, error);
        }

        /// <summary>
        /// This Event is used to report that a message was sent while controller is diconnected
        /// </summary>
        public event EventHandler<AgitoWrapperEventArgs> ConnectionErrorEvent;

        /// <summary>
        /// This is the trigger to invoke the Connection Error Event
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnConnectionErrorEvent(AgitoWrapperEventArgs e)
        {
            ConnectionErrorEvent?.Invoke(this, e);
        }

        /// <summary>
        /// Default Callback for all Async Send Message 
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="response"></param>
        private void ErrorHandlerCallBack(object arg1, AACommEventArgs response)
        {
            CheckResponseError(response);
        }

        #region CommAPI Events

        /// <summary>
        /// Fired when a Reset Message is handled
        /// </summary>
        /// <param name="resetStatus"></param>
        private void CommAPI_OnResetProgress(bool resetStatus)
        {
            if (resetStatus)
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
            throw new AgitoException(AgitoWrapperErrorCodes.API_COMMS_ERROR, obj);
        }
        #endregion



    }
}
