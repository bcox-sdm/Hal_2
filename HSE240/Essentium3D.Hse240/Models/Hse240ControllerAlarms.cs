using CommonApp;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using Axis = Essentium3D.Agito.Core.Axis;

namespace Essentium3D.Hse240.Models
{
    public class Hse240ControllerAlarms : IControllerAlarm
    {
        private readonly bool[] _userProgramsMask;
        public ModelNames ModelName { get; private set; }
        private readonly Controller _controller;
        protected Version _minFirmwareVersion;
        protected Version _minUsuerProgramVersion;

        // Properties for Agito controller axes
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

        public Hse240ControllerAlarms(ModelNames modelName, Controller controller, Dictionary<ControllerWareVersions, Version> minVersions)
        {
            ModelName = modelName;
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

            BoardTempSwap = new AgitoStatusItem<int>(_controller.Messenger, "GBoardTemp", x => x);

            // Initialize List statusItems
            List<IStatusItem> statusItems = new List<IStatusItem>()
            {
                ProgramStatus, BoardTempSwap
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
            var _currentFirmwareVersion = _controller.GetMaskedAgitoVersion();

            return _currentFirmwareVersion.CompareTo(_minFirmwareVersion);
        }

        public int CheckUserProgramVersion()
        {
            return _controller.UPManager.GetVersion().CompareTo(_minUsuerProgramVersion);
        }

    }

}
