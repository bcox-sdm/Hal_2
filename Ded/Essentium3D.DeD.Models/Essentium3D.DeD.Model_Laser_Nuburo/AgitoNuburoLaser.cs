using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Device_Controller_Agito.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.ErrorHandler;
using Google.Protobuf;

namespace DeD.Model_Laser_Nuburo
{

    public enum ErrorCodes
    {
        Placeholder = 4000,
        LaserError = 4001,
        LaserWarning = 4002,
        LaserMustBeEnabledForPulse = 4003,
    }

    public class AgitoNuburoLaser : ModelBase
    {
        public int GasValveOpenDelay => Settings.GasValveOpenDelay;

        private string ConfigFile;
        private LaserSettings Settings;

        public AgitoNuburoLaser(string Name, string ConfigFile)
        {
            this.ConfigFile = ConfigFile;
            Settings = LaserSettings.Load(ConfigFile).Save();

            GatedEventBase.Subscribe(AgitoEvents.MessengerInfo, MessengerInfoHandler);
            GatedEventBase.Subscribe(AppEvents.LaserEnable, LaserEnableHandler);
            GatedEventBase.Subscribe(AppEvents.LaserError, LaserErrorHandler);
            GatedEventBase.Subscribe(AppEvents.LaserWarning, LaserWarningHandler);

            AppEvents.LaserPulse.RegisterEventGate(this, LaserPulseGateHandler);
        }

        private Messenger Messenger101;
        private void MessengerInfoHandler(IDescribe Sender, GatedEventBase ThisEvent, MessengerInfoArgs Args)
        {
            Messenger101 = Args.Messengers[0];
        }

        /// <summary>
        /// In percentage, default = 100, max = 200, min = 10, no effect at 100
        /// </summary>
        public uint PowerOverride
        {
            get => Messenger101.GetRegister<uint>(Registers.Controller101.LASER_OVERRIDE);
            set
            {
                var power = Math.Min(200, value);
                power = Math.Max(10, power);
                Messenger101.SetRegister<uint>(Registers.Controller101.LASER_OVERRIDE, power);
            }
        }

        /// <summary>
        /// In percentage * 10, default = 1000, max = 2000, min = 10.  No effect at 1000
        /// </summary>
        public uint MeltPoolCorrectionFactor
        {
            get => Messenger101.GetRegister<uint>(Registers.Controller101.MELT_POOL_LASER_FACTOR);
            set
            {
                var factor = Math.Min(2000, value);
                factor = Math.Max(10, factor);
                Messenger101.SetRegister<uint>(Registers.Controller101.MELT_POOL_LASER_FACTOR, factor);
            }
        }

        private void SetLaserMode(LaserMode NewMode)
        {
            Messenger101.SetRegister<int>(Registers.Controller101.LASER_MODE, (int) NewMode);
        }

        private bool IsEnabled = false;
        private void LaserEnableHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            IsEnabled = Args.State == eDigitalState.True;
            if (!Args.Completed)
            {
                if (IsEnabled)                                      // Enable laser
                {
                    SetLaserMode(LaserMode.MANUAL_CONTROL);         // Assume manual control.  If a gcode file is run, it will put it into another mode
                                                                    // Manual mode will allow the user to set powers, etc. without interference with the firmware,
                                                                    // which sets the power for normal welding in all other control modes
                    CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserPulse, new DigitalStateArgs() { State = eDigitalState.False }));
                    Messenger101.SetRegister<bool>(Registers.Controller101.LASER_ENABLE, true);
                    Task.Delay(Settings.EnableDelay).Wait();
                }
                else                                                // Disable laser
                {
                    SetLaserMode(LaserMode.DISABLED);
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserPulse, new DigitalStateArgs() { State = eDigitalState.False }));
                    Messenger101.SetRegister<bool>(Registers.Controller101.LASER_ENABLE, false);
                    SetPower(0);
                    Task.Delay(Settings.DisableDelay).Wait();
                }
            }
        }

        private void LaserErrorHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            RaiseHseEvent(new HseEventArgs(Args.B ? ErrorSeverity.Critical : ErrorSeverity.ResolveError, (uint)ErrorCodes.LaserError, ModelNames.LaserNuburo, "LaserError"));
        }

        private void LaserWarningHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            RaiseHseEvent(new HseEventArgs(Args.B ? ErrorSeverity.NonCritical : ErrorSeverity.ResolveError, (uint)ErrorCodes.LaserWarning, ModelNames.LaserNuburo, "LaserWarning"));
        }

        public void SetPower(int power) => Messenger101.SetRegister<int>(Registers.Controller101.LASER_POWER, PowerToMilliVolts(power));

        private int PowerToMilliVolts(int power)
        {
            double alpha = (double)power/100.0;
            return (int)((alpha * Settings.MaxVoltage*1000) + (alpha - 1.0) * Settings.MinVoltage*1000);
        }

        private void LaserPulseGateHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            if (!Args.Completed && Args.State == eDigitalState.True && !IsEnabled)
            {
                AppEvents.LaserPulse.CancelEvent(this, Args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.LaserMustBeEnabledForPulse, 
                                                 ModelNames.LaserNuburo, "Laser must be enabled before it can be pulsed"));
            }
            else
            {
                AppEvents.LaserPulse.ReleaseEvent(this);
            }
        }
        
        public void SaveMeltPoolConstants(double desiredArea, double correctionFactor)
        {
            Settings.DesiredArea = desiredArea;
            Settings.CorrectionFactor = correctionFactor;
            Settings.Save();
        }

        protected override void Dispose(bool Disposing)
        { }
    }
}
