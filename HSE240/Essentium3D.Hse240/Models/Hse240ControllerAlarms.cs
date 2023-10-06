using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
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
    public class Hse240ControllerAlarms : IControllerAlarm, IDescribe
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

            CommonEvents.ResetEventLatch.Event += ResetEventLatchHandler;

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.AlarmMonitorAction, new MonitorActionArgs(() => CheckAlarms())));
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

        protected HseEvents ReportedEvents = HseEvents.NO_EVENT;
        protected void CheckAlarms()
        {
            TaskEvent Task = null;

            // General Controller Errors

            if (ControllerErrorCode == ControllerErrorCodes.USER_PROGRAM_ERROR)
            {
                DoOneEvent(HseEvents.USER_PROGRAM_ERROR, ModelName, $"{ControllerErrorCode}", ref Task);
            }
            else if ((ReportedEvents & HseEvents.USER_PROGRAM_ERROR) != 0)
            {
                ReportedEvents &= ~HseEvents.USER_PROGRAM_ERROR;
                Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.USER_PROGRAM_ERROR,
                                                                                ModelName, ""), Task);
            }

            if (ControllerErrorCode == ControllerErrorCodes.DISCONNECTION)
            {
                DoOneEvent(HseEvents.COMMUNICATION, ModelName, $"{ControllerErrorCode}", ref Task);
            }
            else if ((ReportedEvents & HseEvents.COMMUNICATION) != 0)
            {
                ReportedEvents &= ~HseEvents.COMMUNICATION;
                Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.COMMUNICATION,
                                                                                ModelName, ""), Task);
            }

            if (BoardTempSwap.Value > AxisAlarms.EventSettings.BoardTempAlert)
            {
                DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, ModelNames.SwapAxis, "Hozzle swap axis amplifier is overheating", ref Task);
            }
            else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
            {
                ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                ModelNames.SwapAxis, ""), Task);
            }

            if (Task != null)
                CommonEvents.Processor.AddTask(Task);
        }

        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEvent Task)
        {
            if (!HseBase.DisableEvents.HasFlag(EventToDo))       // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))          // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.NonCritical, (uint)EventToDo, Model, Message), Task);
                }
            }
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

        private void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ReportedEvents = HseEvents.NO_EVENT;
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return typeof(Hse240ControllerAlarms).Name;
        }

        #endregion IDescribe
    }

}
