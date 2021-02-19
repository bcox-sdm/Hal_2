using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System.Linq;
using System;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public class AgitoControllerAlarms : IControllerAlarm
    {
        public string ID { get; }
        public IStatusItem<ProgStat> ProgramStatus { get; private set; }

        public HSE_ControllerErrorCodes ControllerErrorCode
        { 
            get
            {
                HSE_ControllerErrorCodes errorCode = HSE_ControllerErrorCodes.NO_ERROR;
                if (ProgramStatus.Value != ProgStat.RUNNING)
                {
                    errorCode= AgitoErrorMapper.ProgStatToControllerErrors(ProgramStatus.Value);
                }
                if(!_controller.IsConnected)
                    errorCode = HSE_ControllerErrorCodes.DISCONNECTION;
                return errorCode;
            }
        }

        private readonly bool[] _userProgramsMask;
        private readonly Controller _controller;

        public AgitoControllerAlarms(Controller controller)
        {
            _controller = controller;
            ID = controller.Messenger.IpAddress;
            _userProgramsMask = controller.InitialConfiguration.UserProgramsEnabled;
        }

        public List<IStatusItemBase> CreateStatusList()
        {

            ProgramStatus = new AgitoStatusItem<ProgStat>(_controller.Messenger, "AProgStatAll", x=> (ProgStat)x);

            List<IStatusItemBase> statusItems = new List<IStatusItemBase>
            {
                ProgramStatus
            };
            return statusItems;
        }

        public string ReportVendorError()
        {
            string errorReport = "Controller Error Report:\n";
            bool noError = true;
            if (ProgramStatus.Value != ProgStat.RUNNING)
            {
                AgitoErrors[] upErrors = _controller.UPManager.ProgError;
                for (int i = 0; i < AuxiliaryConstants.NUM_OF_THREADS; i++)
                {
                    if(_userProgramsMask[i] && (upErrors[i] != AgitoErrors.NO_ERROR))
                    {
                        errorReport += $"Thread #{i+1}:{AgitoErrorMapper.GetAgitoErrorDescription((int)upErrors[i])}\n";
                    }
                }
                noError = false;
            }
            if (noError)
                errorReport += "No Error";
            return errorReport;
        }
        
        public int CheckFirmwareVersion()
        {

            Version currentVersion = _controller.FirmwareVersion;
            //Logger.WriteLine($"Controller Version: {_controller.Messenger.CommAPI.CurrentConnectionData.ET_IP_Str}: {currentVersion}");
            Version expectedVersion = Version.Parse(_controller.InitialConfiguration.ExpectedFirmwareVersion);
            //Logger.WriteLine($"Expected Version: {expectedVersion}");
            return currentVersion.CompareTo(expectedVersion);
        }

        public bool CheckUserProgramVersion()
        {
            string currentVersion = _controller.UPManager.ProgInfo;
            currentVersion = currentVersion.Split('\r')[8];
            //Logger.WriteLine($"UP Version:{_controller.Messenger.CommAPI.CurrentConnectionData.ET_IP_Str}: {currentVersion}");
            string expectedVersion = _controller.InitialConfiguration.ExpectedUserProgramVersion;
            //Logger.WriteLine($"Expected Version: {expectedVersion}");
            return currentVersion.Equals(expectedVersion);
        }
    }
    
}
