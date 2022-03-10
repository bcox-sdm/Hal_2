using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Interfaces;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System.Linq;
using System;
using Essentium3D.Agito.Domain.Utilities;
using System.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using Essentium3D.HAL.Builder.Enumerations;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms
{
    public class AgitoControllerAlarms : IControllerAlarm
    {
        private readonly bool[] _userProgramsMask;
        private readonly Controller _controller;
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
            // JJF -- Use Data.DataManager.Instance.CompareFirmwareVersions() instead.

            var firmwareVersion280 = HSE_280i.Configuration.HSEVersions.MIN_FW_VERSION;
            var firmwareVersion240 = HSE_240.Configuration.HSEVersions.MIN_FW_VERSION;
            var minFirmwareVersion = Data.DataManager.Instance.Is240Product ? firmwareVersion240 : firmwareVersion280;
            var currentVersion = _controller.FirmwareVersion;
            
            return currentVersion.CompareTo(minFirmwareVersion);
        }

        public int CheckUserProgramVersion()
        {
            var firmwareVersion280 = HSE_280i.Configuration.HSEVersions.MIN_UP_VERSION;
            var firmwareVersion240 = HSE_240.Configuration.HSEVersions.MIN_UP_VERSION;
            var minFirmwareVersion = Data.DataManager.Instance.Is240Product ? firmwareVersion240 : firmwareVersion280;
            var currentVersionStr = _controller.UPManager.ProgInfo;
            var currentVersion = default(Version);
            var parseSuccesful = Version.TryParse(currentVersionStr.Split('\r')[8], out currentVersion);
            
            if (!parseSuccesful)
            {
                currentVersion = new Version("0.0.0.0");
            }

            return currentVersion.CompareTo(minFirmwareVersion);
        }
    }
    
}
