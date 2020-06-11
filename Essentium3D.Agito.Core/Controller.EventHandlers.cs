using AAComm.Services;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        #region Call Back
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
                    messenger.CommAPI.IdentityContainer.NumberOfAxes,
                    (int)GroupMask.All,
                    response.MsgReceived);

                DefragmentAllStat();
                // TODO: check Axis Limits
                // TODO: Sensors and periferals
                RequestAllStat();
            }

        }

        /// <summary>
        /// Callback handler for Register Call
        /// </summary>
        /// <param name="arg1"></param>
        /// <param name="arg2"></param>
        private void OnSendRegisterIsCalled(object arg1, AACommEventArgs arg2)
        {
            _sendRegisterInProgress = false;
        }
        #endregion
    }
}
