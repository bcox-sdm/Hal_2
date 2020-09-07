using AAComm.Services;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler;
using System;
using System.Timers;

namespace Essentium3D.Agito.Domain
{
    public partial class Controller
    {
        // Specify what you want to happen when the Elapsed event is raised.
        private void OnAllStatTimedEvent(object source, ElapsedEventArgs e)
        {
            AllStatTimer.Enabled = false;
            if(this.IsConnected)
                this.RequestAllStat();
            if(this.IsConnected)
                AllStatTimer.Enabled = true;
        }

        /// <summary>
        /// This Event is used to report that one of the safety checks on AllStat has an error
        /// </summary>
        public event EventHandler<string> AllStatErrorEvent;

        /// <summary>
        /// This is the trigger to invoke thge Agito AllStat Error Event
        /// </summary>
        /// <param name="error"></param>
        protected virtual void OnAllStatErrorEvent(string error)
        {
            AllStatErrorEvent?.Invoke(this, error);
        }

        #region AsyncSendMessage CallBack handlers
        /// <summary>
        /// Callback Handler for AllStat 
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="response"></param>
        private void OnAllstatIsCalled(object arg1, AACommEventArgs response)
        {
            if (!response.IsError)
            {
                // TODO AIdentity[25] gives the 127 hardcode 
                AllStat = new AllStatInterpreter(127)
                .ParseAllStatData(GetAxesMask(),
                    Messenger.CommAPI.IdentityContainer.NumberOfAxes,
                    (int)GroupMask.All,
                    response.MsgReceived);

                DefragmentAllStat();
                // TODO: Check Axis Errors
                // TODO: check Axis Limits
                // TODO: Sensors and periferals
            }

        }

        /// <summary>
        /// This Event is used to report that a message to Agito responded with IsError or IsBoot
        /// </summary>
        public event EventHandler<AgitoWrapperEventArgs> AxesErrorEvent;

        /// <summary>
        /// This is the trigger to invoke thge Agito Message Error Event
        /// </summary>
        /// <param name="e"></param>
        protected virtual void OnAxesErrorEvent(AgitoWrapperEventArgs e)
        {
            switch(e.Code)
            {
                case AgitoWrapperErrorCodes.AXES_CONNECTION_ERROR:
                    this.AllStatTimer.Stop();
                    break;
            }
            AxesErrorEvent?.Invoke(this, e);
        }


        private void OnConnectionErrorHandler(object sender, AgitoWrapperEventArgs e)
        {
            this.AllStatTimer.Stop();
            this.Disconnect();
        }

        /*
        /// <summary>
        /// Callback handler for Register Call
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnSendRegisterIsCalled(object arg1, AACommEventArgs arg2)
        {
            _sendRegisterInProgress = false;
        }
        */
        #endregion
    }
}
