using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Models
{
    public class AgitoControllerAlarms : IControllerAlarmHse
    {
        private readonly bool[] _userProgramsMask;
        private readonly Controller _controller;
        public string ID { get; }
        public IStatusItemHse<ProgStat> ProgramStatus { get; private set; }
        public HSE_ControllerErrorCodes ControllerErrorCode
        {
            get
            {
                HSE_ControllerErrorCodes errorCode = HSE_ControllerErrorCodes.NO_ERROR;
                if (ProgramStatus.Value != ProgStat.RUNNING)
                {
                    errorCode = AgitoErrorMapper.ProgStatToControllerErrors(ProgramStatus.Value);
                }
                if (!_controller.IsConnected)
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

        public List<IStatusItemBaseHse> CreateStatusList()
        {

            ProgramStatus = new AgitoStatusItem<ProgStat>(_controller.Messenger, "AProgStatAll", x => (ProgStat)x);

            List<IStatusItemBaseHse> statusItems = new List<IStatusItemBaseHse>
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
                    if (_userProgramsMask[i] && upErrors[i] != AgitoErrors.NO_ERROR)
                    {
                        errorReport += $"Thread #{i + 1}:{AgitoErrorMapper.GetAgitoErrorDescription((int)upErrors[i])}\n";
                    }
                }
                noError = false;
            }
            if (noError)
            {
                errorReport += "No Error";
            }

            return errorReport;
        }

        public int CheckFirmwareVersion()
        {
            // JJF -- Use Data.DataManager.Instance.CompareFirmwareVersions() instead.

            var minFirmwareVersion = Data.DataManager.Instance.MinFwVersion;
            var currentVersion = _controller.FirmwareVersion;

            return currentVersion.CompareTo(minFirmwareVersion);
        }

        public int CheckUserProgramVersion()
        {
            var minFirmwareVersion = Data.DataManager.Instance.MinUpVersion;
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
