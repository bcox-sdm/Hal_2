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
using MongoDB.Bson.Serialization.Serializers;
using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;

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

        protected AxisErrorCodes _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR | AxisErrorCodes.POSITION_ERROR | AxisErrorCodes.MOTOR_OVERCURRENT | AxisErrorCodes.OVER_CURRENT | 
                                                       AxisErrorCodes.PHASE_OVER_CURRENT | AxisErrorCodes.VELOCITY_ERROR;
        protected AxisErrorCodes _noncriticalAxisErrors => ~AxisErrorCodes.NO_ERROR & ~_criticalAxisErrors;

        protected AxisErrorCodes Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(FaultStatus.Value) | 
                                           AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | 
                                           AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);

        // Flags
        public bool isAxisCriticalError => (Errors & _criticalAxisErrors) != AxisErrorCodes.NO_ERROR;
        public bool isAxisNonCriticalError => (Errors & _noncriticalAxisErrors) != AxisErrorCodes.NO_ERROR;

        // There are several issues and multiple points of truth here.
        //  1) the boolean flags above try to define what is critical and satisfy the IToolAlarm used in the past, but they ignore the current printer state
        //  2) The HseEvents AXES_CRITICAL_ERRORS and AXES_NON_CRITICAL_ERROR enum values agglomerate multiple errors.
        //          This hides the original error, making it more difficult to test and diagnose.
        //          It also designates whether the error is critical or noncritical without regard to the current printer state.
        //  3) The criticality of each error is also stated by the ErrorSeverity enum specified as part of HseEventArgs and perhaps modified in later error triage routines
        //  4) IToolAlarm contains information about multiple models.  It would be more modular if it contained information about only the model implementing it.
        //  5) Currently all machines except the 240 depend on IToolAlarm being implemented.
        //  6) The CheckAlarms() method of each machine (except the 240) must know about all models since each machine model doesn't check itself.

        // At some point when convenient in refactoring, we should eliminate the boolean flags and agglomerating HSEEvents in 1 and 2.  Each model should check its own alarms.
        // Until then, we will define:
        //      1) a list of PrinterStates for each HseEvents value that, if the event occurs, the severity will be critical
        //      2) a second list of PrinterStates for each HseEvents value that, if the event occurs, the severity will be noncritical
        // If the event occurs and the printer state is in the Critical State list for that event, it will be critical.  If not and it is in the noncritical list, it is noncritical.
        //      If not in either list, it will be Informational.

        // Define printer states where an error is a critical error
        protected Dictionary<HseEvents, MainState> CriticalStates = new Dictionary<HseEvents, MainState>()
        {
            {HseEvents.AXES_CRITICAL_ERRORS, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY |
                                                                         MainState.MAINTENANCE | MainState.PAUSED | MainState.ENABLING | MainState.COMMUTATING | MainState.CONNECTING) },
            {HseEvents.AXES_NON_CRITICAL_ERROR, MainState.UNKNOWN},
            {HseEvents.AMPLIFIER_OVERHEAT, PrinterStates.AllStates | MainState.ENABLING | MainState.COMMUTATING },
        };

        // Define printer states where an error is a warning error
        protected Dictionary<HseEvents, MainState> NonCriticalStates = new Dictionary<HseEvents, MainState>()
        {
            {HseEvents.AXES_CRITICAL_ERRORS, MainState.UNKNOWN },
            {HseEvents.AXES_NON_CRITICAL_ERROR, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY |
                                                                         MainState.MAINTENANCE | MainState.PAUSED | MainState.ENABLING | MainState.COMMUTATING | MainState.CONNECTING)  },
            {HseEvents.AMPLIFIER_OVERHEAT, PrinterStates.AllStates | MainState.ENABLING | MainState.COMMUTATING },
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

            FaultStatus = new AgitoStatusItem<ConFlt>(Axis, "ConFlt", x => (ConFlt)x, x => TaskEvent.Make(this, gEventID.ControllerFault, new Int2String2Args(x) { I = (int)Axis.PortId, I2 = (int)x }));

            HWProtectBits = new AgitoStatusItem<HWProtectBits>(Axis, "HWProtectBits", x => (HWProtectBits)x, x => TaskEvent.Make(this, gEventID.HWProtectBits, new IntIntArgs() { I = (int)Axis.PortId, I2 = (int)x }));

            StatReg = new AgitoStatusItem<StatReg>(Axis, "StatReg", x => (StatReg)x, x => TaskEvent.Make(this, gEventID.StatusRegister, new IntIntArgs() { I = (int)Axis.PortId, I2 = (int)x }));

            CiStatus_1 = new AgitoStatusItem<CiStatus_1>(Axis, "CIStatus[1]", x => (CiStatus_1)x, x => TaskEvent.Make(this, gEventID.CiStatus1, new IntIntArgs() { I = (int)Axis.PortId, I2 = (int)x }));

            BoardTemp = boardTemp;

            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.AlarmMonitorAction, new MonitorActionArgs(() => CheckAlarm())));

            CommonEvents.PrinterState.Event += PrinterStateHandler;
            CommonEvents.ResetEventLatch.Event += ResetEventLatchHandler;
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

        protected MainState PrinterState = MainState.UNKNOWN;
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
                DoOneEvent(HseEvents.AXES_CRITICAL_ERRORS, ModelName, ReportVendorError(), ref Task);
            }
            else if ((ReportedEvents & HseEvents.AXES_CRITICAL_ERRORS) != 0)
            {
                ReportedEvents &= ~HseEvents.AXES_CRITICAL_ERRORS;
                Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_CRITICAL_ERRORS,
                                                                                ModelName, ""), Task);
            }

            if (isAxisNonCriticalError)
            {
                DoOneEvent(HseEvents.AXES_NON_CRITICAL_ERROR, ModelName, ReportVendorError(), ref Task);
            }
            else if ((ReportedEvents & HseEvents.AXES_NON_CRITICAL_ERROR) != 0)
            {
                ReportedEvents &= ~HseEvents.AXES_NON_CRITICAL_ERROR;
                Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_NON_CRITICAL_ERROR,
                                                                                ModelName, ""), Task);
            }

            if (BoardTemp.Value > EventSettings.BoardTempAlert)
            {
                DoOneEvent(HseEvents.AMPLIFIER_OVERHEAT, ModelName, $"{ModelName} amplifier is overheating", ref Task);
            }
            else if ((ReportedEvents & HseEvents.AMPLIFIER_OVERHEAT) != 0)
            {
                ReportedEvents &= ~HseEvents.AMPLIFIER_OVERHEAT;
                Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AMPLIFIER_OVERHEAT,
                                                                                ModelName, ""), Task);
            }

            if (Task != null)
                CommonEvents.Processor.AddTask(Task);
        }

        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEvent Task)
        {
            if (!HseBase.DisableEvents.HasFlag(EventToDo))          // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))             // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    ErrorSeverity Severity = ErrorSeverity.Information;
                    MainState ApplicableStates = MainState.UNKNOWN;
                    CriticalStates.TryGetValue(EventToDo, out ApplicableStates);
                    if ((ApplicableStates & PrinterState) != 0)
                        Severity = ErrorSeverity.Critical;
                    else
                    {
                        NonCriticalStates.TryGetValue(EventToDo, out ApplicableStates);
                        if ((ApplicableStates & PrinterState) != 0)
                            Severity = ErrorSeverity.NonCritical;
                    }

                    Task = new TaskEvent(this, CommonEvents.HseEvent, new HseEventArgs(Severity, (uint)EventToDo, Model, Message), Task);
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

