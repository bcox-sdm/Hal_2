using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Internal.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class AxisStatus : IDescribe
    {
        private AgitoMainAxis Axis;
        private ModelNames AxisName;

        protected AxisErrorCodes _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR;
        protected AxisErrorCodes _noncriticalAxisErrors => ~AxisErrorCodes.NO_ERROR & ~_criticalAxisErrors;

        protected AxisErrorCodes Errors => AgitoErrorMapper.ConFltToHSEAxisErrors(ConFlt.Value) | AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);

        // Flags
        public bool isAxisCriticalError => (Errors & _criticalAxisErrors) != AxisErrorCodes.NO_ERROR;
        public bool isAxisNonCriticalError => (Errors & _noncriticalAxisErrors) != AxisErrorCodes.NO_ERROR;

        private Dictionary<HseEvents, MainState> CriticalStates = new Dictionary<HseEvents, MainState>()
        {
            {HseEvents.AXES_CRITICAL_ERRORS, PrinterStates.AllStates & ~(MainState.SHUTTING_DOWN | MainState.INITIALIZING | MainState.DISCONNECTED | MainState.STANDBY | MainState.MAINTENANCE | MainState.PAUSED | MainState.ENABLING | MainState.COMMUTATING) },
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

        internal AgitoStatusItem<ConFlt> ConFlt { get; private set; }

        internal AgitoStatusItem<HWProtectBits> HWProtectBits { get; private set; }

        internal AgitoStatusItem<StatReg> StatReg { get; private set; }

        internal AgitoStatusItem<CiStatus_1> CiStatus_1 { get; private set; }

        protected HseEvents ReportedEvents = HseEvents.NO_EVENT;

        public AxisStatus(ModelNames axisName, AgitoMainAxis axis)
        {
            Axis = axis;
            AxisName = axisName;

            _criticalAxisErrors = AxisErrorCodes.CRITICAL_ERROR | AxisErrorCodes.POSITION_ERROR | AxisErrorCodes.MOTOR_OVERCURRENT | AxisErrorCodes.OVER_CURRENT | AxisErrorCodes.PHASE_OVER_CURRENT | AxisErrorCodes.VELOCITY_ERROR;
            InitializeItems();

            AppEvents.PrinterState.Event += PrinterStateHandler;
        }

        private void InitializeItems()
        {
            ConFlt = new AgitoStatusItem<ConFlt>(Axis, "ConFlt", x => (ConFlt)x, x => new TaskEvent(this, AppEvents.ControllerFault, new Int2String2Args(x) { I = (int)AxisID.X, I2 = (int)x }));

            HWProtectBits = new AgitoStatusItem<HWProtectBits>(Axis, "HWProtectBits", x => (HWProtectBits)x, x => new TaskEvent(this, AppEvents.HWProtectBits, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));

            StatReg = new AgitoStatusItem<StatReg>(Axis, "StatReg", x => (StatReg)x, x => new TaskEvent(this, AppEvents.StatusRegister, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));

            CiStatus_1 = new AgitoStatusItem<CiStatus_1>(Axis, "CIStatus[1]", x => (CiStatus_1)x, x => new TaskEvent(this, AppEvents.CiStatus1, new IntIntArgs() { I = (int)AxisID.X, I2 = (int)x }));
        }

        public List<IStatusItem> CreateStatusList()
        {
            List<IStatusItem> statusItems = new List<IStatusItem>
            {
                ConFlt,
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

        public void CheckAlarm()
        {
            TaskEvent Task = null;

            if (isAxisCriticalError)

            {
                DoOneEvent(HseEvents.AXES_CRITICAL_ERRORS, AxisName, ReportVendorError(), ref Task);
            }
            else if ((ReportedEvents & HseEvents.AXES_CRITICAL_ERRORS) != 0)
            {
                ReportedEvents &= ~HseEvents.AXES_CRITICAL_ERRORS;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_CRITICAL_ERRORS,
                                                                                AxisName, ""), Task);
            }

            if (isAxisNonCriticalError)
            {
                DoOneEvent(HseEvents.AXES_NON_CRITICAL_ERROR, AxisName, ReportVendorError(), ref Task);
            }
            else if ((ReportedEvents & HseEvents.AXES_NON_CRITICAL_ERROR) != 0)
            {
                ReportedEvents &= ~HseEvents.AXES_NON_CRITICAL_ERROR;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.AXES_NON_CRITICAL_ERROR,
                                                                                AxisName, ""), Task);
            }

            if (Task != null)
                CommonEvents.Processor.AddTask(Task);
        }

        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEvent Task)
        {
            if (!DisableEvents.HasFlag(EventToDo))               // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))          // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    MainState ApplicableCriticalStates = PrinterStates.AllStates;
                    CriticalStates.TryGetValue(EventToDo, out ApplicableCriticalStates);

                    ErrorSeverity Severity = (ApplicableCriticalStates & PrinterState) != 0 ? ErrorSeverity.Critical : ErrorSeverity.Information;

                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(Severity, (uint)EventToDo, Model, Message), Task);
                }
            }
        }

        public string ReportVendorError()
        {
            string errorReport = "";
            if (Errors != AxisErrorCodes.NO_ERROR)
            {
                errorReport = $"Axis {Axis.ID}: Error Report:\n";
                if (ConFlt.Value != Agito.Domain.ConFlt.NO_FAULT)
                    errorReport += AgitoErrorMapper.GetAgitoErrorDescription((int)ConFlt.Value) + "\n";
                AxisErrorCodes error = AgitoErrorMapper.StatRegToHSEAxisErrors(StatReg.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1.Value);
                if (error != AxisErrorCodes.NO_ERROR)
                    errorReport += $"{error} \n";
            }
            return errorReport;
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "") { return $"Axis {AxisName}"; }

        #endregion

    }
}

