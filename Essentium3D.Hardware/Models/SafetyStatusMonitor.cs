using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hardware.Models
{
    public class SafetyStatusMonitor : IHardware, IDescribe
    {
        private enum ErrorCodes
        {
            Unsafe = 100,
        }

        public eSafetyStatus LastStatus = eSafetyStatus.Unknown;

        public SafetyStatusMonitor()
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.SafetyStatus, new SafetyStatusArgs(eSafetyStatus.Unknown),
                                           new TaskEvent(this, AppEvents.MonitorAction, new MonitorActionArgs(() => ReportSafetyStatus()))));
        }

        private void ReportSafetyStatus()
        {
            SafetyStatus NewSafetyStatus = IoBoardV1.Instance.GetSafetyFlags();

            eSafetyStatus safetyStatus;

            bool IsCriticalError = true;

            switch (NewSafetyStatus)
            {
                case SafetyStatus.Normal:
                    safetyStatus = eSafetyStatus.Normal;
                    IsCriticalError = false;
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
                    IsCriticalError = false;
                    break;
            }

            if (safetyStatus != LastStatus)
            {
                TaskEvent Task = new TaskEvent(this, AppEvents.SafetyStatus, new SafetyStatusArgs(safetyStatus));

                if ((LastStatus == eSafetyStatus.Normal  || LastStatus == eSafetyStatus.Unknown) && IsCriticalError)
                {                                                   // Transition from normal to a new critical error
                                                                    // Ignore unknown, likely temporary disconnection, dealt with elsewhere
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.Critical, (uint) ErrorCodes.Unsafe, 
                                                                                    Describe(), "Machine safety issue"), Task);
                }
                else if (safetyStatus == eSafetyStatus.Normal && LastStatus != eSafetyStatus.Unknown)
                {                                                   // Transition from critical error to normal
                    Task = new TaskEvent(this, AppEvents.HseEvent, new HseEventArgs(ErrorSeverity.ResolveError, (uint) ErrorCodes.Unsafe, 
                                                                                    Describe(), ""), Task);
                }

                CommonEvents.Processor.AddTask(Task);

                LastStatus = safetyStatus;
            }
        }

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "")
        {
            return typeof(SafetyStatus).Name;
        }

        #endregion IDescribe
    }
}