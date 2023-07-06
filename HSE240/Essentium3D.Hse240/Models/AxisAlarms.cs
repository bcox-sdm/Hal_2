using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using Essentium3D.Internal.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class AxisAlarms : IToolAlarm, IDescribe
    {
        private Axis Axis;

        public ToolHeadId ID { get; }
        public ModelNames ModelName { get; }

        public AxisErrorCodes X_Errors { get; }                     // Difficult to remove IToolAlarm without affecting 280, ded at lot.  Opted to just add unused values here to satisfy interface.
        public AxisErrorCodes Y_Errors { get; }                     // Not used
        public AxisErrorCodes Z_Errors { get; }                     // Not used
        public List<AxisErrorCodes> AxisList { get; }               // Not used
        public bool isAxisError { get; }                            // Not used

        protected AxisErrorCodes _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR;
        protected AxisErrorCodes _noncriticalAxisErrors => ~AxisErrorCodes.NO_ERROR & ~_criticalAxisErrors;

        protected AxisErrorCodes Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(FaultStatus.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);

        // Flags
        public bool isAxisCriticalError => (Errors & _criticalAxisErrors) != AxisErrorCodes.NO_ERROR;
        public bool isAxisNonCriticalError => (Errors & _noncriticalAxisErrors) != AxisErrorCodes.NO_ERROR;

        private Dictionary<HseEvents, MainState> CriticalStates = new Dictionary<HseEvents, MainState>()
        {
            {HseEvents.AXES_CRITICAL_ERRORS, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY | 
                                                                         MainState.MAINTENANCE | MainState.PAUSED | MainState.ENABLING | MainState.COMMUTATING | MainState.CONNECTING) },
            {HseEvents.AXES_NON_CRITICAL_ERROR, MainState.UNKNOWN},
            {HseEvents.USER_PROGRAM_ERROR, PrinterStates.AllStates & ~(MainState.DISCONNECTED)},
            {HseEvents.COMMUNICATION, PrinterStates.AllStates & ~(MainState.PAUSED)},
            {HseEvents.AMPLIFIER_OVERHEAT, PrinterStates.AllStates | MainState.ENABLING | MainState.COMMUTATING },
            {HseEvents.SOFTWARE_ERROR, MainState.UNKNOWN },
            {HseEvents.TOUCHSENSOR_ERROR, MainState.UNKNOWN},
            {HseEvents.FILAMENT_RUNOUT, MainState.UNKNOWN},
            {HseEvents.THERMAL_RUNAWAY, PrinterStates.AllStates & ~(MainState.MAINTENANCE) },
            {HseEvents.FILAMENT_LOAD_TIMEOUT, MainState.UNKNOWN},
            {HseEvents.AXES_CALIBRATION_ERROR, MainState.UNKNOWN},
        };

        internal AgitoStatusItem<ConFlt> FaultStatus { get; private set; }

        internal AgitoStatusItem<HWProtectBits> HWProtectBits { get; private set; }

        internal AgitoStatusItem<StatReg> StatReg { get; private set; }

        internal AgitoStatusItem<CiStatus_1> CiStatus_1 { get; private set; }

        public IStatusItem<int> BoardTemp { get; private set; }

        protected HseEvents ReportedEvents = HseEvents.NO_EVENT;

        public static EventSettingsCommon EventSettings;

        public AxisAlarms(ModelNames axisName, Axis axis, AgitoStatusItem<int> boardTemp)
        {
            Axis = axis;
            ModelName = axisName;

            _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR | AxisErrorCodes.POSITION_ERROR | AxisErrorCodes.MOTOR_OVERCURRENT | AxisErrorCodes.OVER_CURRENT | AxisErrorCodes.PHASE_OVER_CURRENT | AxisErrorCodes.VELOCITY_ERROR;

            FaultStatus = new AgitoStatusItem<ConFlt>(Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent(this, AppEvents.ControllerFault, new Int2String2Args(x) { I = (int)Axis.PortId, I2 = (int)x }));

            HWProtectBits = new AgitoStatusItem<HWProtectBits>(Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent(this, AppEvents.HWProtectBits, new IntIntArgs() { I = (int)Axis.PortId, I2 = (int)x }));

            StatReg = new AgitoStatusItem<StatReg>(Axis, "StatReg", x => (StatReg)x, x => new TaskEvent(this, AppEvents.StatusRegister, new IntIntArgs() { I = (int)Axis.PortId, I2 = (int)x }));

            CiStatus_1 = new AgitoStatusItem<CiStatus_1>(Axis, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent(this, AppEvents.CiStatus1, new IntIntArgs() { I = (int)Axis.PortId, I2 = (int)x }));

            BoardTemp = boardTemp;

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.AlarmMonitorAction, new MonitorActionArgs(() => CheckAlarm())));

            AppEvents.PrinterState.Event += PrinterStateHandler;
            AppEvents.ResetEventLatch.Event += ResetEventLatchHandler;
        }

        public List<IStatusItem> CreateStatusList()
        {
            List<IStatusItem> statusItems = new List<IStatusItem>
            {
                FaultStatus,
                HWProtectBits,
                StatReg,
                CiStatus_1
            };

            return statusItems;
        }

        MainState PrinterState = MainState.UNKNOWN;
        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        private void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ReportedEvents = HseEvents.NO_EVENT;
        }

        public void CheckAlarm()
        {
            TaskEvent Task = null;

            if (isAxisCriticalError)
            {
                DoOneEvent(HseEvents.AXES_CRITICAL_ERRORS, ModelName, ReportVendorError(), ref Task, ErrorSeverity.Critical);
            }
            else if ((ReportedEvents & HseEvents.AXES_CRITICAL_ERRORS) != 0)
            {
                ReportedEvents &= ~HseEvents.AXES_CRITICAL_ERRORS;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_CRITICAL_ERRORS,
                                                                                ModelName, ""), Task);
            }

            if (isAxisNonCriticalError)
            {
                DoOneEvent(HseEvents.AXES_NON_CRITICAL_ERROR, ModelName, ReportVendorError(), ref Task, ErrorSeverity.NonCritical);
            }
            else if ((ReportedEvents & HseEvents.AXES_NON_CRITICAL_ERROR) != 0)
            {
                ReportedEvents &= ~HseEvents.AXES_NON_CRITICAL_ERROR;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_NON_CRITICAL_ERROR,
                                                                                ModelName, ""), Task);
            }

            if (BoardTemp.Value > EventSettings.BoardTempAlert)
            {
                DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, ModelName, $"{ModelName} amplifier is overheating", ref Task, ErrorSeverity.Critical);
            }
            else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
            {
                ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                ModelName, ""), Task);
            }

            if (Task != null)
                CommonEvents.Processor.AddTask(Task);
        }

        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEvent Task, ErrorSeverity severity)
        {
            if (!HseBase.DisableEvents.HasFlag(EventToDo))          // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))             // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    MainState ApplicableCriticalStates = PrinterStates.AllStates;
                    CriticalStates.TryGetValue(EventToDo, out ApplicableCriticalStates);

                    ErrorSeverity Severity = (ApplicableCriticalStates & PrinterState) != 0 ? severity : ErrorSeverity.Information;

                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(Severity, (uint)EventToDo, Model, Message), Task);
                }
            }
        }

        public string ReportVendorError()
        {
            string errorReport = "";
            if (Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport = $"{ModelName} Error Report:\n";
                if (FaultStatus.Value != Agito.Domain.ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)FaultStatus.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
            }
            return errorReport;
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "") { return ModelName.ToString(); }

        #endregion

    }
}

