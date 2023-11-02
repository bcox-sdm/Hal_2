using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Enumerations;
using Essentium3D.DeD.Interfaces;
using Essentium3D.DeD.Settings;
using Essentium3D.Hardware.Models;
using Essentium3D.Support.Extensions;
using System;
using System.Threading.Tasks;

namespace Essentium3D.DeD.Models
{
    public class AgitoNuburoLaser : NuburoA0650laser, IDedLaser, IDescribe
    {
        public IOModule _IOPort;
        private PortId _port;

        public override bool IsEnabled => _IOPort.GetDigitalOutput(_settings.EnableDOut);
        public bool IsPulseEnabled => _IOPort.GetDigitalOutput(_settings.PulseSignalDOut);

        public override bool GasValveOpen { 
            get => _IOPort.GetDigitalOutput(_settings.GasValveDOut); 
            set => _IOPort.Messenger.SetRegister<bool>(Registers.Controller101.LASER_ARGON, value);
                                                                    // digital output is "owned" by firmware, command through register to write
        }

        public int GasValveOpenDelay => _settings.GasValveOpenDelay;

        private LaserSettings _settings;

        public AgitoNuburoLaser(LaserSettings settings, Messenger messenger)
        {
            _port = settings.Port.ParseEnum<PortId>();
            _settings = settings;
            _IOPort = new IOModule(_port, messenger);

            CommonEvents.Processor.AddTask(new TaskEvent<DoubleMethodArgs>(this, AppEvents.LaserPowerControlMethod, new DoubleMethodArgs(AdjustMeltPoolFactor)));

            GatedEventBase.Subscribe(AppEvents.EStopPressed, EStopPressedHandler);
            GatedEventBase.Subscribe(AppEvents.LaserEnable, LaserEnableHandler);
            GatedEventBase.Subscribe(AppEvents.LaserAiming, LaserAimingHandler);
        }

        /// <summary>
        /// In percentage, default = 100, max = 200, min = 10, no effect at 100
        /// </summary>
        public override uint PowerOverride
        {
            get => _IOPort.Messenger.GetRegister<uint>(Registers.Controller101.LASER_OVERRIDE);
            set
            {
                var power = Math.Min(200, value);
                power = Math.Max(10, power);
                _IOPort.Messenger.SetRegister<uint>(Registers.Controller101.LASER_OVERRIDE, power);
            }
        }

        private void EStopPressedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B)
            {
                Disable();
            }
        }

        /// <summary>
        /// In percentage * 10, default = 1000, max = 2000, min = 10.  No effect at 1000
        /// </summary>
        public uint MeltPoolCorrectionFactor
        {
            get => _IOPort.Messenger.GetRegister<uint>(Registers.Controller101.MELT_POOL_LASER_FACTOR);
            set
            {
                var factor = Math.Min(2000, value);
                factor = Math.Max(10, factor);
                _IOPort.Messenger.SetRegister<uint>(Registers.Controller101.MELT_POOL_LASER_FACTOR, factor);
            }
        }

        private void SetLaserMode(LaserMode NewMode)
        {
            _IOPort.Messenger.SetRegister<int>(Registers.Controller101.LASER_MODE, (int) NewMode);
        }

        public override void Disable() => CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.LaserEnable, new BoolArgs() { B = false }));
                                                                    // Include for compatibility with ILaser

        public override void Enable() => CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.LaserEnable, new BoolArgs() { B = true }));
                                                                    // Include for compatibility with ILaser

        private void LaserEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            if (Args.B)                                             // Enable laser
            {
                SetLaserMode(LaserMode.MANUAL_CONTROL);             // Assume manual control.  If a gcode file is run, it will put it into another mode
                                                                    // Manual mode will allow the user to set powers, etc. without interference with the firmware,
                                                                    // which sets the power for normal welding in all other control modes
                StopLaser();
                _IOPort.Messenger.SetRegister<bool>(Registers.Controller101.LASER_ENABLE, true);
                Task.Delay(_settings.EnableDelay).Wait();
            }
            else                                                    // Disable laser
            {
                SetLaserMode(LaserMode.DISABLED);
                _IOPort.Messenger.SetRegister<bool>(Registers.Controller101.LASER_ENABLE, false);
                StopLaser();
                SetPower(0);
                Task.Delay(_settings.DisableDelay).Wait();
            }
        }

        private void LaserAimingHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            _IOPort.Messenger.SetRegister<bool>(Registers.Controller101.LASER_AIM, Args.B);
        }

        public override bool GetErrorSignal() => _IOPort.GetDigitalInput(_settings.ErrorSignalDIn);

        public override bool GetLaserStatus() => _IOPort.GetDigitalInput(_settings.LaserStatusDIn);

        public override bool GetWarningSignal() => _IOPort.GetDigitalInput(_settings.WarningSignalDIn);

        public override void SetPower(int power) => _IOPort.Messenger.SetRegister<int>(Registers.Controller101.LASER_POWER, PowerToMilliVolts(power));

        private int PowerToMilliVolts(int power)
        {
            double alpha = (double)power/100.0;
            return (int)((alpha * MaxVoltage*1000) + (alpha - 1.0) * MinVoltage*1000);
        }

        public override void StartAiming() => CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.LaserAiming, new BoolArgs() { B =  true }));
                                                                    // Include for compatibility with ILaser

        public override void StopAiming() => CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, AppEvents.LaserAiming, new BoolArgs() { B = false }));
                                                                    // Include for compatibility with ILaser

        public override void StartLaser()
        {
            if(IsEnabled)
            {
                _IOPort.Messenger.SetRegister<bool>(Registers.Controller101.LASER_PULSE, true);
            }
        }
        
        public override void StopLaser() => _IOPort.Messenger.SetRegister<bool>(Registers.Controller101.LASER_PULSE, false);

        private int _laserMask;
        /// <summary>
        /// Set all laser outputs to 0
        /// </summary>
        public override void Abort()
        {
            Disable();
        }

        /// <summary>
        /// Adjust laser power based on melt pool Area, specified in mm2
        /// </summary>
        /// <param name="Area">Area of melt pool, specified in mm2</param>
        private void AdjustMeltPoolFactor(double Area)
        {
            MeltPoolCorrectionFactor = (uint) Math.Round(_settings.CorrectionFactor * (_settings.DesiredArea - Area) + 1000);
        }

        public void SaveMeltPoolConstants(double desiredArea, double correctionFactor)
        {
            _settings.DesiredArea = desiredArea;
            _settings.CorrectionFactor = correctionFactor;
            _settings.Save();
        }

        #region IDescribe

        public string Describe(string Preface = "")
        {
            return typeof(AgitoNuburoLaser).Name;
        }

        #endregion IDescribe
    }
}
