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

            if (safetyStatus != LastStatus)
            {
                CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.SafetyStatus, new SafetyStatusArgs(safetyStatus)));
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