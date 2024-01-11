using Common.Events;
using Common.GatedEvents;
using Essentium3D.Internal.Domain.Enums;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    public class SafetyStatusMonitor : BaseArgs, IHardware, IDescribe
    {
        public eSafetyStatus LastStatus = eSafetyStatus.SafetyStatusUnknown;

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

        /// <summary>
        /// Set which safety status are allowed errors during maintenance
        /// </summary>
        List<eSafetyStatus> MaintenanceAllowedErrors = new List<eSafetyStatus>() { eSafetyStatus.OpenLid, eSafetyStatus.OpenFrontDoor };

        public SafetyStatusMonitor()
        {
            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            GatedEventBase.Subscribe(CommonEvents.ResetEventLatch, ResetEventLatchHandler);

            CommonEvents.Processor.AddTask(new TaskEvent<SafetyStatusArgs>(this, CommonEvents.SafetyStatus, new SafetyStatusArgs() { SafetyStatus = eSafetyStatus.SafetyStatusUnknown },
                                           new TaskEvent<MonitorActionArgs>(this, CommonEvents.AlarmMonitorAction, new MonitorActionArgs(() => ReportSafetyStatus()))));
        }

        MainState PrinterState = MainState.INITIALIZING;

        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        private void ResetEventLatchHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            LastStatus = eSafetyStatus.SafetyStatusUnknown;
        }

        private void ReportSafetyStatus()
        {
            // Get latest safety status
            SafetyStatus NewSafetyStatus = IoBoardV1.Instance.GetSafetyFlags();

            // Map safety status to event Safety state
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
                    safetyStatus = eSafetyStatus.OpenEstop;
                    break;
                default:
                    safetyStatus = eSafetyStatus.SafetyStatusUnknown;
                    break;
            }

            //Check if safety statys should be critical or non critical
            MainState ApplicableCriticalStates = PrinterStates.AllStates;
            CriticalStates.TryGetValue(NewSafetyStatus, out ApplicableCriticalStates);
            ErrorSeverity Severity = (ApplicableCriticalStates & PrinterState) != 0 ? ErrorSeverity.Critical : ErrorSeverity.NonCritical;

            // Check if in Maintenance to bypass door or lid open
            if (PrinterState == MainState.MAINTENANCE)
            {
                if (MaintenanceAllowedErrors.Contains(safetyStatus))
                {
                    Severity = ErrorSeverity.Information;
                }
            }

            // Report Status 
            if (safetyStatus != LastStatus)
            {
                TaskEventBase Task = new TaskEvent<SafetyStatusArgs>(this, CommonEvents.SafetyStatus, new SafetyStatusArgs() { SafetyStatus = safetyStatus });

                if ((safetyStatus != eSafetyStatus.Normal) && (LastStatus == eSafetyStatus.Normal  || LastStatus == eSafetyStatus.SafetyStatusUnknown))
                {                                                   // Transition from normal to a new error
                                                                    // Ignore unknown, likely temporary disconnection, dealt with elsewhere
                    Task = HseEventArgs.Task(this, new HseEventArgs(Severity, (uint)safetyStatus, 
                                                                                    ModelNames.SafetyMonitor, $"Machine safety issue {safetyStatus}"), Task);
                }
                else if (safetyStatus == eSafetyStatus.Normal && LastStatus != eSafetyStatus.SafetyStatusUnknown)
                {                                                   // Transition from error to normal
                    Task = HseEventArgs.Task(this, new HseEventArgs(ErrorSeverity.ResolveError, (uint)safetyStatus,
                                                                                    ModelNames.SafetyMonitor, ""), Task);
                }

                CommonEvents.Processor.AddTask(Task);

                LastStatus = safetyStatus;
            }
        }

        #region IDescribe

        public override string Describe(string Preface = "")
        {
            return typeof(SafetyStatus).Name;
        }

        #endregion IDescribe
    }
}