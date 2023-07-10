using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.Hse240.Settings;
using Essentium3D.Storage.Model.MaterialManagment;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class Hse240ToolheadAlarms : IToolAlarm, IDescribe
    {
        //public AxisErrorCodes H1_Errors => ConFltH1.Value | AgitoErrorMapper.StatRegToHSEAxisErrors(StatRegH1.Value) | AgitoErrorMapper.CIStatus_1ToHSEAxisErrors(CiStatus_1_H1.Value); //

        // Flags
        public IStatusItem<bool> Hozzle0Safety { get; private set; }
        public IStatusItem<bool> Hozzle1Safety { get; private set; }
        public IStatusItem<int> JammingCounter { get; private set; }

        //public bool _jamCounterActivated = false;

        //public bool IsJammed { get => _jamCounterActivated || E_Errors.HasFlag(AxisErrorCodes.POSITION_ERROR); }

        public ToolHeadId ID { get; }
        public ModelNames ModelName { get; }

        public AxisErrorCodes X_Errors { get; }                     // Difficult to remove IToolAlarm without affecting 280, ded at lot.  Opted to just add unused values here to satisfy interface.
        public AxisErrorCodes Y_Errors { get; }                     // Not used
        public AxisErrorCodes Z_Errors { get; }                     // Not used
        public List<AxisErrorCodes> AxisList { get; }               // Not used
        public bool isAxisError { get; }                            // Not used
        public bool isAxisCriticalError => false;                   // Not used
        public bool isAxisNonCriticalError => false;                // Not used

        public IStatusItem<double> VacuumPressure { get; private set; }
        private VacuumBedPWMSettings VacuumBedSettings;

        public Hse240ToolheadAlarms(List<AgitoToolheadBase> toolheads, VacuumBedPWMSettings vacuumBedSettings, bool enableZMonitor = true)
        {
            VacuumBedSettings = vacuumBedSettings;
            var toolhead = toolheads[0];
            var hozzleSafety = toolhead.HozzleSafetyStatus as AgitoDigitalInput;
            Hozzle0Safety = new AgitoStatusItem<bool>(hozzleSafety.Axis, "DInPort", x => (x & 1 << hozzleSafety.InputNum - 1) != 0, x => new TaskEvent(toolhead, AppEvents.ToolHeadRelayOn, new IntBoolArgs() {I = 0, B = x }));

            toolhead = toolheads[1];
            hozzleSafety = toolhead.HozzleSafetyStatus as AgitoDigitalInput;
            Hozzle1Safety = new AgitoStatusItem<bool>(hozzleSafety.Axis, "DInPort", x => (x & 1 << hozzleSafety.InputNum - 1) != 0, x => new TaskEvent(toolhead, AppEvents.ToolHeadRelayOn, new IntBoolArgs() { I = 1, B = x }));

            JammingCounter = new AgitoStatusItem<int>(toolhead.Extruder as AgitoExtruder, (toolhead.Extruder as AgitoExtruder).JamDetectionCounter.Mnemonic, x => x, x => new TaskEvent(toolhead, AppEvents.JammingCounter, new IntArgs() { I = x }));            
            VacuumPressure = new AgitoStatusItem<double>((toolhead.X as AgitoMainAxis).Messenger, "AAInPort[1]", x => x, x => new TaskEvent(toolhead, AppEvents.VacuumPressure, new DoubleArgs() { D = x }));       

            AppEvents.ResetEventLatch.Event += ResetEventLatchHandler;

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.AlarmMonitorAction, new MonitorActionArgs(() => CheckAlarm())));
        }

        public List<IStatusItem> CreateStatusList()
        {
            List<IStatusItem> statusItems = new List<IStatusItem>()
            {
                Hozzle0Safety,
                Hozzle1Safety,
                VacuumPressure,
            };

            return statusItems;
        }

        protected HseEvents ReportedEvents0 = HseEvents.NO_EVENT;
        protected HseEvents ReportedEvents1 = HseEvents.NO_EVENT;
        public void CheckAlarm()
        {
            TaskEvent Task = null;

            if (Hozzle0Safety.Value)
            {
                DoOneEvent(HseEvents.HOZZLE_SAFETY_BOARD, ModelNames.ToolHead0, "Hozzle Temperature read is out of limits or disconnected", ref Task, ref ReportedEvents0);
            }
            else if ((ReportedEvents0 & HseEvents.HOZZLE_SAFETY_BOARD) != 0)
            {
                ReportedEvents0 &= ~HseEvents.HOZZLE_SAFETY_BOARD;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.HOZZLE_SAFETY_BOARD,
                                                                                ModelNames.ToolHead0, ""), Task);
            }
 
            if (Hozzle1Safety.Value)
            {
                DoOneEvent(HseEvents.HOZZLE_SAFETY_BOARD, ModelNames.ToolHead1, "Hozzle Temperature read is out of limits or disconnected", ref Task, ref ReportedEvents1);
            }
            else if ((ReportedEvents1 & HseEvents.HOZZLE_SAFETY_BOARD) != 0)
            {
                ReportedEvents1 &= ~HseEvents.HOZZLE_SAFETY_BOARD;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.HOZZLE_SAFETY_BOARD,
                                                                                ModelNames.ToolHead1, ""), Task);
            }

            // Vacuum bed pressure monitor
            if (VacuumPressure.Value >= VacuumBedSettings.MinVacuumPressure & VacuumBedSettings.IsVacuumMonitorEnabled)
            {
                var message = "Vaccum pressure has dropped below threshold";
                DoOneEvent(HseEvents.VACUUM_BED_PRESSURE, ModelNames.ToolHead0, message, ref Task, ref ReportedEvents0);
            }
            else if ((ReportedEvents0 & HseEvents.VACUUM_BED_PRESSURE) != 0)
            {
                ReportedEvents0 &= ~HseEvents.VACUUM_BED_PRESSURE;
                Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)HseEvents.VACUUM_BED_PRESSURE,
                                                                                ModelNames.ToolHead0, ""), Task);
            }

            if (Task != null)
                CommonEvents.Processor.AddTask(Task);
        }


        protected void DoOneEvent(HseEvents EventToDo, ModelNames Model, string Message, ref TaskEvent Task, ref HseEvents ReportedEvents)
        {
            if (!HseBase.DisableEvents.HasFlag(EventToDo))       // Not ignoring this event
            {
                if (!ReportedEvents.HasFlag(EventToDo))          // Haven't reported yet
                {
                    ReportedEvents |= EventToDo;
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.NonCritical, (uint)EventToDo, Model, Message), Task);
                }
            }
        }

        public new string ReportVendorError()
        {
             return "";
        }

        private void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ReportedEvents0 = HseEvents.NO_EVENT;
            ReportedEvents1 = HseEvents.NO_EVENT;
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "") { return "Toolhead"; }

        #endregion

    }
}
