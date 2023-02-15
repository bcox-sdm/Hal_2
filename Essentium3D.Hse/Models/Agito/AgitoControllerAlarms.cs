using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public class AgitoControllerAlarms : IControllerAlarm
    {
        private readonly bool[] _userProgramsMask;
        private readonly Controller _controller;
        protected Version _minFirmwareVersion;
        protected Version _minUsuerProgramVersion;

        // Properties for Agito controller BoardTemp alarms
        public IStatusItem<int> BoardTempX    { get; private set; }   
        public IStatusItem<int> BoardTempY    { get; private set; }   
        public IStatusItem<int> BoardTempZ    { get; private set; }   
        public IStatusItem<int> BoardTempE    { get; private set; }   
        public IStatusItem<int> BoardTempH0   { get; private set; }  
        public IStatusItem<int> BoardTempH1   { get; private set; }  
        public IStatusItem<int> BoardTempSwap { get; private set; }
        public string ID { get; }
        public IStatusItem<ProgStat> ProgramStatus { get; private set; }
        public ControllerErrorCodes ControllerErrorCode
        {
            get
            {
                ControllerErrorCodes errorCode = ControllerErrorCodes.NO_ERROR;
                if (ProgramStatus.Value != ProgStat.RUNNING)
                {
                    errorCode = AgitoErrorMapper.ProgStatToControllerErrors(ProgramStatus.Value);
                }
                if (!_controller.IsConnected)
                    errorCode = ControllerErrorCodes.DISCONNECTION;
                return errorCode;
            }
        }
        public AgitoControllerAlarms(Controller controller, Dictionary<ControllerWareVersions, Version> minVersions)
        {
            _controller = controller;
            ID = controller.Messenger.IpAddress;
            _userProgramsMask = controller.InitialConfiguration.UserProgramsEnabled;
            _minFirmwareVersion = minVersions[ControllerWareVersions.Firmware];
            _minUsuerProgramVersion = minVersions[ControllerWareVersions.UserProgram];
        }
        public List<IStatusItem> CreateStatusList()
        {
            ProgramStatus = new AgitoStatusItem<ProgStat>(_controller.Messenger, "AProgStatAll", x => (ProgStat)x);

            // Read BoardTemp values from Agito controllers
            BoardTempX    = new AgitoStatusItem<int>(_controller.Messenger, "ABoardTemp", x => x);
            BoardTempY    = new AgitoStatusItem<int>(_controller.Messenger, "BBoardTemp", x => x);
            BoardTempZ    = new AgitoStatusItem<int>(_controller.Messenger, "CBoardTemp", x => x);
            BoardTempE    = new AgitoStatusItem<int>(_controller.Messenger, "DBoardTemp", x => x);
            BoardTempH0   = new AgitoStatusItem<int>(_controller.Messenger, "EBoardTemp", x => x);
            BoardTempH1   = new AgitoStatusItem<int>(_controller.Messenger, "FBoardTemp", x => x);
            BoardTempSwap = new AgitoStatusItem<int>(_controller.Messenger, "GBoardTemp", x => x);

            // Initialize List statusItems
            List<IStatusItem> statusItems = new List<IStatusItem>
            {
                ProgramStatus, BoardTempX, BoardTempY, BoardTempZ, BoardTempE, BoardTempH0, BoardTempH1, BoardTempSwap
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
            var _currentFirmwareVersion = _controller.FirmwareVersion;

            return _currentFirmwareVersion.CompareTo(_minFirmwareVersion);
        }

        public int CheckUserProgramVersion()
        {
            var _currentUsuerProgramVersion = _controller.UPManager.ProgInfo;
            
            var currentVersion = default(Version);

            var parseSuccesful = Version.TryParse(_currentUsuerProgramVersion.Split('\r')[8], out currentVersion);

            if (!parseSuccesful)
            {
                currentVersion = new Version("0.0.0.0");
            }

            return currentVersion.CompareTo(_minUsuerProgramVersion);
        }

    }

}
