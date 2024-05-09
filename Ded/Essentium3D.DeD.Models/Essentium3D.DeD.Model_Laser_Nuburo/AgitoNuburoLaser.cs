using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using Device_Controller_Agito.Events;
using Essentium3D.Agito.Core;
using Essentium3D.Internal.Domain.Enums;

namespace DeD.Model_Laser_Nuburo
{

    public enum ErrorCodes
    {
        Placeholder = 4000,
        LaserError = 4001,
        LaserWarning = 4002,
        LaserMustBeEnabledForPulse = 4003,
        EnableLaserBeforeTestFire = 4004,
        ResolveLaserWarningBeforeEnable = 4005,
        ResolveLaserErrorBeforeEnable = 4006,
        ResolveLaserWarningBeforeTestFire = 4007,
        ResolveLaserErrorBeforeTestFire = 4008,
        LaserTurnedOff = 4009,
        LaserNotTurningOn = 4010,
        LaserNotTurningOff = 4011,
        MustBeConnected = 4012,
        ResolveLaserWarningBeforeAimingLaserEnable = 4013,
        ResolveLaserErrorBeforeAimingLaserEnable = 4014,
    }

    public class AgitoNuburoLaser : ModelBase, IDescribe
    {
        public int GasValveOpenDelay => Settings.GasValveOpenDelay;

        private string ConfigFile;
        private LaserSettings Settings;

        public AgitoNuburoLaser(string Name, string ConfigFile) : base(Name)
        {
            this.ConfigFile = ConfigFile;
            Settings = LaserSettings.Load(ConfigFile).Save();

            GatedEventBase.Subscribe(AgitoEvents.MessengerInfo, MessengerInfoHandler);
            GatedEventBase.Subscribe(CommonEvents.IOInitComplete, IOInitCompleteHandler);
            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);

            AppEvents.LaserEnabled.RegisterEventGate(this, LaserEnabledGateHandler);
            GatedEventBase.Subscribe(AppEvents.LaserEnabled, LaserEnabledHandler);

            AppEvents.LaserAimingOn.RegisterEventGate(this, LaserAimingOnGateHandler);
            GatedEventBase.Subscribe(AppEvents.LaserError, LaserErrorHandler);
            GatedEventBase.Subscribe(AppEvents.LaserWarning, LaserWarningHandler);
            GatedEventBase.Subscribe(AppEvents.LaserStatus, LaserStatusHandler);

            AppEvents.LaserTestFire.RegisterEventGate(this, LaserTestFireGateHandler);
            GatedEventBase.Subscribe(AppEvents.LaserTestFire, LaserTestFireHandler);

            AppEvents.LaserPulse.RegisterEventGate(this, LaserPulseGateHandler);
            GatedEventBase.Subscribe(AppEvents.PowerCalSlope, PowerCalSlopeHandler);
            GatedEventBase.Subscribe(AppEvents.PowerCalYIntercept, PowerCalYInterceptHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
            GatedEventBase.Subscribe(AppEvents.EStopPressed, EStopPressedHandler);
        }

        private Messenger Messenger101;
        private void MessengerInfoHandler(IDescribe Sender, GatedEventBase ThisEvent, MessengerInfoArgs Args)
        {
            Messenger101 = Args.Messengers[0];

            var maxLaserPower = Settings.PowerCalSlope * Settings.MaxVoltage + Settings.PowerCalYIntercept;
            Logger.WriteInfo($"MaxLaserPower: {maxLaserPower}");
            CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, AppEvents.MaxLaserPower, new IntArgs() { I = (int)Math.Round(maxLaserPower) }));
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

        private void IOInitCompleteHandler(IDescribe sender, GatedEventBase thisEvent, BaseArgs args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserPulse, new DigitalStateArgs(false),
                                           new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false),
                                           new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserAimingOn, new DigitalStateArgs(false), 
                                           new TaskEvent<DigitalStateArgs>(this, AppEvents.ArgonValveOpen, new DigitalStateArgs(false),
                                           new TaskEvent<DoubleArgs>(this, AppEvents.PowerCalSlope, new DoubleArgs() { D = Settings.PowerCalSlope },
                                           new TaskEvent<DoubleArgs>(this, AppEvents.PowerCalYIntercept, new DoubleArgs() { D = Settings.PowerCalYIntercept },
                                           new TaskEvent<IntArgs>(this, AppEvents.MaxLaserVoltage, new IntArgs() { I = Settings.MaxVoltage }
                                           ))))))));
        }

        private MainState PrinterState;
        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            PrinterState = Args.PrinterState;
        }

        private bool LaserEnabled = false;
        private void LaserEnabledGateHandler(IDescribe sender, GatedEventBase thisEvent, DigitalStateArgs args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before enabling/disabling laser";
                Logger.WriteDebug("StartMove, " + message);
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if (args.State == eDigitalState.False)                  // Always release event if turning off
                thisEvent.ReleaseEvent(this);
            else if (LaserWarning)
            {
                var msg = $"Laser warning in effect, please resolve before enabling laser";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.ResolveLaserWarningBeforeEnable, ModelNames.LaserNuburo, msg));
                thisEvent.CancelEvent(this, args);
            }
            else if (LaserError)
            {
                var msg = $"Laser error in effect, please resolve before enabling laser";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.ResolveLaserErrorBeforeEnable, ModelNames.LaserNuburo, msg));
                thisEvent.CancelEvent(this, args);
            }
            else
                thisEvent.ReleaseEvent(this);
        }

        private AutoResetEvent LaserOnEvent = new AutoResetEvent(false);

        /// <summary>
        /// Miscellaneous actions required when laser enable status changes
        /// 
        /// Note that event will also be subscribed to by the Controller, which will turn on the laser enable output.
        /// 
        /// </summary>
        /// <param name="Sender"></param>
        /// <param name="ThisEvent"></param>
        /// <param name="Args"></param>
        private void LaserEnabledHandler(IDescribe Sender, GatedEventBase ThisEvent, DigitalStateArgs Args)
        {
            LaserEnabled = Args.State == eDigitalState.True;
            Logger.WriteInfo($"LaserEnabledHandler, Enabling: {LaserEnabled}, Completed: {Args.Completed}");
            if (!Args.Completed)
            {
                if (LaserEnabled)                                   // Enabling laser
                {
                    SetLaserMode(LaserMode.MANUAL_CONTROL);         // Assume manual control.  If a gcode file is run, it will put it into another mode
                                                                    // Manual mode will allow the user to set powers, etc. without interference with the firmware,
                                                                    // which sets the power for normal welding in all other control modes
                    CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserPulse, new DigitalStateArgs(false)));
                    if (!WaitForLaserToRespond(true, Settings.EnableDelay))
                    {
                        ThisEvent.CancelEvent(this, Args);
                        var msg = "Laser not turning on in allowed time, check laser key switch";
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.LaserNotTurningOn, ModelNames.LaserNuburo, msg));
                        CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false)));
                        return;
                    }
                }
                else                                                // Disabling laser
                {
                    SetLaserMode(LaserMode.DISABLED);
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserPulse, new DigitalStateArgs(false)));
                    SetPower(0);
                    Task.Delay(Settings.DisableDelay).Wait();
                    if (!WaitForLaserToRespond(false, Settings.DisableDelay))
                    {
                        var msg = "Laser not turning off in allowed time";
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.LaserNotTurningOff, ModelNames.LaserNuburo, msg));
                        ThisEvent.CancelEvent(this, Args);
                        return;
                    }
                }
            }
        }

        private bool WaitForLaserToRespond(bool desiredState, int allowedDelay)
        {
            LaserOnEvent.Reset();
            int trys = 3;
            while (LaserStatusOn != desiredState && trys > 0)
            {
                LaserOnEvent.WaitOne(allowedDelay);
                trys--;
            }

            return (LaserStatusOn == desiredState);
        }

        public void StartLaser()
        {
            if (LaserEnabled)
            {
                Messenger101.SetRegister<bool>(Registers.Controller101.LASER_PULSE, true);
            }
        }

        public void StopLaser() => Messenger101.SetRegister<bool>(Registers.Controller101.LASER_PULSE, false);

        private void LaserAimingOnGateHandler(IDescribe sender, GatedEventBase thisEvent, DigitalStateArgs args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before operations involving the laser";
                Logger.WriteDebug("StartMove, " + message);
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if (args.State == eDigitalState.False)                  // Always release event if turning off
                thisEvent.ReleaseEvent(this);
            else if (LaserWarning)
            {
                var msg = $"Laser warning in effect, please resolve before enabling aiming laser";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.ResolveLaserWarningBeforeAimingLaserEnable, ModelNames.LaserNuburo, msg));
                thisEvent.CancelEvent(this, args);
            }
            else if (LaserError)
            {
                var msg = $"Laser error in effect, please resolve before enabling aiming laser";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.ResolveLaserErrorBeforeAimingLaserEnable, ModelNames.LaserNuburo, msg));
                thisEvent.CancelEvent(this, args);
            }
            else
                thisEvent.ReleaseEvent(this);
        }

        private bool LaserError = false;
        private void LaserErrorHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            LaserError = Args.B;
            ErrorSeverity thisErrorSeverity;
            string msg;
            if (LaserError)
            {
                msg = "Laser error in effect. Check chiller and Emergency Stop.  Clear error by toggling laser key";
                thisErrorSeverity = PrinterState == MainState.PRINTING ? ErrorSeverity.Critical : ErrorSeverity.NonCritical;
            }
            else
            {
                msg = "";
                thisErrorSeverity = ErrorSeverity.ResolveError;
            }
            RaiseHseEvent(new HseEventArgs(thisErrorSeverity, (uint)ErrorCodes.LaserError, ModelNames.LaserNuburo, msg));
        }

        private bool LaserWarning = false;
        private void LaserWarningHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            ErrorSeverity thisErrorSeverity;
            LaserWarning = Args.B;
            string msg;
            if (LaserWarning)
            {
                thisErrorSeverity = ErrorSeverity.NonCritical;
                msg = "Laser warning in effect. Check chiller.";
            }
            else
            {
                thisErrorSeverity = ErrorSeverity.ResolveError;
                msg = "";
            }
            RaiseHseEvent(new HseEventArgs(thisErrorSeverity, (uint)ErrorCodes.LaserWarning, ModelNames.LaserNuburo, msg));
        }

        public void SetPower(int power) => Messenger101.SetRegister<int>(Registers.Controller101.LASER_POWER, PowerToMilliVolts(power));

        private int PowerToMilliVolts(int power)
        {
            var voltage = (power <= 0 ? 0 : (power - Settings.PowerCalYIntercept)/ Settings.PowerCalSlope);
            if (voltage < 0) voltage = 0;
            if (voltage > Settings.MaxVoltage) voltage = Settings.MaxVoltage;

            return (int)(Math.Round(voltage * 1000));
        }

        private bool LaserStatusOn = false;
        private void LaserStatusHandler(IDescribe sender, GatedEventBase thisEvent, BoolArgs args)
        {
            LaserStatusOn = args.B;
            LaserOnEvent.Set();

            if (!LaserStatusOn)
            {
                if (LaserEnabled)                                   // Laser must have been turned off at the key, because it wasn't turned off by the user
                {
                    var msg = "Laser turned off";
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false),
                                                   new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.LaserTurnedOff, ModelNames.LaserNuburo, msg))));
                }
            }
        }

        private void LaserTestFireGateHandler(IDescribe sender, GatedEventBase thisEvent, IntIntArgs args)
        {
            if (!LaserEnabled)
            {
                var msg = "Please enable laser before test firing";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.EnableLaserBeforeTestFire, ModelNames.LaserNuburo, msg));
                thisEvent.CancelEvent(this, args);
            }
            else if (LaserWarning)
            {
                var msg = $"Laser warning in effect, please resolve before firing laser";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.ResolveLaserWarningBeforeTestFire, ModelNames.LaserNuburo, msg));
                thisEvent.CancelEvent(this, args);
            }
            else if (LaserError)
            {
                var msg = $"Laser error in effect, please resolve before firing laser";
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.ResolveLaserErrorBeforeTestFire, ModelNames.LaserNuburo, msg));
                thisEvent.CancelEvent(this, args);
            }
            else
                thisEvent.ReleaseEvent(this);
        }

        private void LaserTestFireHandler(IDescribe Sender, GatedEventBase ThisEvent, IntIntArgs Args)
        {
            SetPower(Args.I);
            CommonEvents.Processor.DoTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.ArgonValveOpen, new DigitalStateArgs(true)));
            Thread.Sleep(Settings.GasValveOpenDelay);
            Logger.WriteDebug($"Test Fire at {Args.I} watts for {Args.I2} milliseconds");
            StartLaser();
            Thread.Sleep(Args.I2);
            StopLaser();
            Thread.Sleep(1000);
            CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.ArgonValveOpen, new DigitalStateArgs(false)));
        }

        private void LaserPulseGateHandler(IDescribe sender, GatedEventBase thisEvent, DigitalStateArgs args)
        {
            if (!Messenger101.IsConnected)
            {
                string message = "Must be connected to the controller before powering laser";
                Logger.WriteDebug("StartMove, " + message);
                thisEvent.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MustBeConnected, ModelNames.ToolHead0, message));
            }
            else if ((!args.Completed  || !LaserEnabled) && args.State == eDigitalState.True)
            {
                AppEvents.LaserPulse.CancelEvent(this, args);
                RaiseHseEvent(new HseEventArgs(ErrorSeverity.Information, (uint)ErrorCodes.LaserMustBeEnabledForPulse, 
                                                 ModelNames.LaserNuburo, "Laser must be enabled before it can be powered"));
            }
            else 
            {
                AppEvents.LaserPulse.ReleaseEvent(this);
            }
        }

        private void PowerCalSlopeHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (Settings.PowerCalSlope != Args.D)
            {
                Settings.PowerCalSlope = Args.D;
                Settings.Save();
            }
        }

        private void PowerCalYInterceptHandler(IDescribe Sender, GatedEventBase ThisEvent, DoubleArgs Args)
        {
            if (Settings.PowerCalYIntercept != Args.D)
            {
                Settings.PowerCalYIntercept = Args.D;
                Settings.Save();
            }
        }

        private bool IsAborted = false;
        private void IsAbortedHandler(IDescribe sender, GatedEventBase thisEvent, BoolArgs args)
        {
            IsAborted = args.B;
            if (IsAborted)
            {
                if (LaserEnabled)
                {
                    Logger.WriteDebug("Disabling laser...");
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false)));
                }
            }
        }

        private void EStopPressedHandler(IDescribe sender, GatedEventBase thisEvent, BoolArgs args)
        {
            if (args.B)
            {
                if (LaserEnabled)
                    CommonEvents.Processor.AddTask(new TaskEvent<DigitalStateArgs>(this, AppEvents.LaserEnabled, new DigitalStateArgs(false)));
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
