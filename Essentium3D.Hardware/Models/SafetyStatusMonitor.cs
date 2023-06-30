using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class SafetyStatusMonitor : IHardware, IDescribe
    {
        public eSafetyStatus LastStatus = eSafetyStatus.Unknown;

        /// <summary>
        /// Set key to all possible errors for this model
        /// Set value to the summation of all printer states that should lead to a critical error
        /// </summary>
        private Dictionary<SafetyStatus, MainState> CriticalStates = new Dictionary<SafetyStatus, MainState>()
        {
            {SafetyStatus.Normal, MainState.UNKNOWN },
            {SafetyStatus.OpenThermalFuse, PrinterStates.OperatingStates},
            {SafetyStatus.OpenThermostat, PrinterStates.OperatingStates },
            {SafetyStatus.OpenFrontDoor, PrinterStates.OperatingStates },
            {SafetyStatus.OpenLid, PrinterStates.OperatingStates },
            {SafetyStatus.OpenEStop, PrinterStates.OperatingStates },
        };
        List<eSafetyStatus> MaintenanceAllowedErrors = new List<eSafetyStatus>() { eSafetyStatus.OpenLid, eSafetyStatus.OpenFrontDoor };


        public SafetyStatusMonitor()
        {
            AppEvents.PrinterState.Event += PrinterStateHandler;
            AppEvents.ResetEventLatch.Event += ResetEventLatchHandler;

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.SafetyStatus, new SafetyStatusArgs(eSafetyStatus.Unknown),
                                           new TaskEvent(this, AppEvents.AlarmMonitorAction, new MonitorActionArgs(() => ReportSafetyStatus()))));
        }

        MainState PrinterState = MainState.INITIALIZING;

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        private void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            LastStatus = eSafetyStatus.Unknown;
        }

        private void ReportSafetyStatus()
        {
            SafetyStatus NewSafetyStatus = IoBoardV1.Instance.GetSafetyFlags();

            eSafetyStatus safetyStatus;

            switch (NewSafetyStatus)
            {
                case SafetyStatus.Normal:
                    safetyStatus = eSafetyStatus.Normal;
                    break;
                case SafetyStatus.OpenThermalFuse:
                    safetyStatus = eSafetyStatus.OpenThermalFuse;
                    break;
                case SafetyStatus.OpenThermostat:
                    safetyStatus = eSafetyStatus.OpenThermostat;
                    break;
                case SafetyStatus.OpenFrontDoor:
                    safetyStatus = eSafetyStatus.OpenFrontDoor;
                    break;
                case SafetyStatus.OpenLid:
                    safetyStatus = eSafetyStatus.OpenLid;
                    break;
                case SafetyStatus.OpenEStop:
                    safetyStatus = eSafetyStatus.OpenEStop;
                    break;
                default:
                    safetyStatus = eSafetyStatus.Unknown;
                    break;
            }

            MainState ApplicableCriticalStates = PrinterStates.AllStates;
            CriticalStates.TryGetValue(NewSafetyStatus, out ApplicableCriticalStates);
            ErrorSeverity Severity = (ApplicableCriticalStates & PrinterState) != 0 ? ErrorSeverity.Critical : ErrorSeverity.NonCritical;

            if (PrinterState == MainState.MAINTENANCE)
            {
                if (MaintenanceAllowedErrors.Contains(safetyStatus))
                {
                    Severity = ErrorSeverity.Information;
                }
            }

            if (safetyStatus != LastStatus)
            {
                TaskEvent Task = new TaskEvent(this, AppEvents.SafetyStatus, new SafetyStatusArgs(safetyStatus));

                if ((safetyStatus != eSafetyStatus.Normal) && (LastStatus == eSafetyStatus.Normal  || LastStatus == eSafetyStatus.Unknown))
                {                                                   // Transition from normal to a new error
                                                                    // Ignore unknown, likely temporary disconnection, dealt with elsewhere
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(Severity, (uint)safetyStatus, 
                                                                                    ModelNames.SafetyMonitor, $"Machine safety issue {safetyStatus}"), Task);
                }
                else if (safetyStatus == eSafetyStatus.Normal && LastStatus != eSafetyStatus.Unknown)
                {                                                   // Transition from error to normal
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint)safetyStatus,
                                                                                    ModelNames.SafetyMonitor, ""), Task);
                }

                CommonEvents.Processor.AddTask(Task);

                LastStatus = safetyStatus;
            }
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return typeof(SafetyStatus).Name;
        }

        #endregion IDescribe
    }
}