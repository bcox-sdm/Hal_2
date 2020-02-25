using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Connection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        #region Call Back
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
                // TODO: Sensors and periferic
                GenerateAllStat();
            }

        }
        private void OnSendRegisterIsCalled(object arg1, AACommEventArgs arg2)
        {
            _sendRegisterInProgress = false;
        }

        #endregion
    }
}
