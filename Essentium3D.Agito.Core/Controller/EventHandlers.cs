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
                AllStat = new AllStatInterpreter()
                .ParseAllStatData(GetAxesMask(),
                    messenger.CommAPI.IdentityContainer.NumberOfAxes,
                    (int)GroupMask.All,
                    response.MsgReceived);

                DefragmentAllStat();
                // TODO: Check fault, if exist throw abort, if posible stop machine
                // TODO: check Axis Limits
                // TODO: Sensors and periferic



                GenerateAllStat();
            }

        }

        
        #endregion
    }
}
