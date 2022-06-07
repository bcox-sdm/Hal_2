using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;

namespace Essentium3D.Hse280.Models
{
    public partial class HSE280iBase
    {
        #region Peripheral Status

        public IStatusItemHse<LoggerState> LoggerState { get; set; }

        public IStatusItemHse<bool>[] BuildVolumeLightsStatus { get; set; } = new IStatusItemHse<bool>[2];

        public IStatusItemHse<bool> CalibrationSensorStatus { get; set; }

        public ISyncBedStatusHse280 SyncBedStatus { get; set; }

        public IStatusItemHse<bool> PressureSensorStatus { get; private set; }

        public IStatusItemHse<bool> VacuumBedStatus { get; private set; }

        #endregion Peripheral Status

        public ISyncAxesAlarmsHse280 SyncAxesAlarms { get; set; }

        public void CreatePeripheralStatus()
        {
            LoggerState = new AgitoStatusItem<LoggerState>(Messenger101, "ALoggerStatus[3]", x => (LoggerState)x);
            _statusMonitor.agitoStatusItems.Add(LoggerState);

            DigitalOutput buildVolumeLights1 = BuildVolumeLights[0] as DigitalOutput;
            BuildVolumeLightsStatus[0] = new AgitoStatusItem<bool>(buildVolumeLights1.Axis, "DOutPort", x => (x & (1 << buildVolumeLights1.OutputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(BuildVolumeLightsStatus[0]);

            DigitalOutput buildVolumeLights2 = BuildVolumeLights[1] as DigitalOutput;
            BuildVolumeLightsStatus[1] = new AgitoStatusItem<bool>(buildVolumeLights2.Axis, "DOutPort", x => (x & (1 << buildVolumeLights2.OutputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(BuildVolumeLightsStatus[1]);

            CalibrationSensorStatus = new AgitoStatusItem<bool>((CalibrationSensor as DigitalInput).Axis, "DInPort", x => (x & (1 << (CalibrationSensor as DigitalInput).InputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(CalibrationSensorStatus);

            SyncBedStatus = new AgitoSyncBedStatus280(SynchronizedAxes);
            _statusMonitor.agitoStatusItems.AddRange((SyncBedStatus as AgitoSyncBedStatus280).CreateStatusList());

            DigitalInput pressureSensor = PressureAlarm as DigitalInput;
            PressureSensorStatus = new AgitoStatusItem<bool>(pressureSensor.Axis, "DInPort", x => (x & (1 << pressureSensor.InputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(PressureSensorStatus);

            DigitalOutput vacuumBed = VacuumBed as DigitalOutput;
            VacuumBedStatus = new AgitoStatusItem<bool>(vacuumBed.Axis, "DOutPort", x => (x & (1 << vacuumBed.OutputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(VacuumBedStatus);

            SyncAxesAlarms = new AgitoSyncAxesAlarms280(SynchronizedAxes);
            _alarmsMonitor.agitoStatusItems.AddRange((SyncAxesAlarms as AgitoSyncAxesAlarms280).CreateStatusList());
        }
    }
}
