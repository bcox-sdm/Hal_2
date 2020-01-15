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
        public Controller(int type, string ipAddress)
        {
            IpAddress = ipAddress;
            Messenger = new Messenger(type, ipAddress);
        }

        
        
        
        
        #region Private Methods
        private void GenerateAllStat()
        {
            if (IsConnected)
            {
                var message = $"AAllStat[{GetAxesMask()}],{(int)GroupMask.All}";
                Messenger.SendMessage(OnAllstatIsCalled, message, MessageType.About);
            }
        }
        private string StartServer(string path)
        {
            return Messenger.StartServer(path);
        }
        private void CreateCNC()
        {
            CNC = new CNC(Messenger);
        }
        private int GetAxesMask()
        {
            int axesMask = 0;
            foreach (var axis in AllAxes)
            {
                int mask = 0x1 << ((int)axis.Id - 65);
                axesMask |= mask;
            }

            return axesMask;
        }
        #endregion
        #region Call Back
        private void OnAllstatIsCalled(object arg1, AACommEventArgs response)
        {
            if (!response.IsError)
            {
                AllStat = new AllStatInterpreter()
                .ParseAllStatData(GetAxesMask(),
                    Messenger.CommAPI.IdentityContainer.NumberOfAxes,
                    (int)GroupMask.All,
                    response.MsgReceived);
                // TODO: Check fault, if exist throw abort, if posible stop machine
                // TODO: check Axis Limits
                // TODO: Sensors and periferic
                // 
                GenerateAllStat();
            }

        }
        #endregion
    }
}