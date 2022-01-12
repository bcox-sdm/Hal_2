using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Alarms;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Status;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i
{
    public partial class HSE280iBase
    {
        #region Peripheral Status

        public IStatusItem<LoggerState> LoggerState { get; set; }

        public IMcodeStatus McodeStatus { get; set; }

        public IStatusItem<bool>[] BuildVolumeLightsStatus { get; set; } = new IStatusItem<bool>[2];

        public IStatusItem<bool> CalibrationSensorStatus { get; set; }

        public ISyncBedStatus SyncBedStatus { get; set; }

        public IStatusItem<bool> PressureSensorStatus { get; private set; }

        public IStatusItem<bool> VacuumBedStatus { get; private set; }

        #endregion Peripheral Status


        public ISyncAxesAlarms SyncAxesAlarms { get; set; }



        void CreatePeripheralStatus()
        {
            // Status 
            
            LoggerState = new AgitoStatusItem<LoggerState>(Messenger101, "ALoggerStatus[3]", x => (LoggerState)x);
            _statusMonitor.agitoStatusItems.Add(LoggerState);

            McodeStatus = new AgitoMcodeStatus(new List<Messenger> { Messenger101, Messenger103 });
            _statusMonitor.agitoStatusItems.AddRange((McodeStatus as AgitoMcodeStatus).CreateStatusList());

            DigitalOutput buildVolumeLights1 = BuildVolumeLights[0] as DigitalOutput;
            BuildVolumeLightsStatus[0] = new AgitoStatusItem<bool>(buildVolumeLights1.Axis, "DOutPort", x => (x & (1 << buildVolumeLights1.OutputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(BuildVolumeLightsStatus[0]);

            DigitalOutput buildVolumeLights2 = BuildVolumeLights[1] as DigitalOutput;
            BuildVolumeLightsStatus[1] = new AgitoStatusItem<bool>(buildVolumeLights2.Axis, "DOutPort", x => (x & (1 << buildVolumeLights2.OutputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(BuildVolumeLightsStatus[1]);

            CalibrationSensorStatus = new AgitoStatusItem<bool>((CalibrationSensor as DigitalInput).Axis, "DInPort", x => (x & (1 << (CalibrationSensor as DigitalInput).InputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(CalibrationSensorStatus);

            SyncBedStatus =  new AgitoSyncBedStatus(SynchronizedAxes);
            _statusMonitor.agitoStatusItems.AddRange((SyncBedStatus as AgitoSyncBedStatus).CreateStatusList());

            DigitalInput pressureSensor = PressureAlarm as DigitalInput;
            PressureSensorStatus = new AgitoStatusItem<bool>(pressureSensor.Axis, "DInPort", x => (x & (1 << pressureSensor.InputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(PressureSensorStatus);

            DigitalOutput vacuumBed = VacuumBed as DigitalOutput;
            VacuumBedStatus = new AgitoStatusItem<bool>(vacuumBed.Axis, "DOutPort", x => (x & (1 << vacuumBed.OutputNum - 1)) != 0);
            _statusMonitor.agitoStatusItems.Add(VacuumBedStatus);

            // Alarms

            // Sync Axes Alarms
            SyncAxesAlarms = new AgitoSyncAxesAlarms(SynchronizedAxes);
            _alarmsMonitor.agitoStatusItems.AddRange((SyncAxesAlarms as AgitoSyncAxesAlarms).CreateStatusList());



        }
    }
}
