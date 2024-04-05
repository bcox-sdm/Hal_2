using Common;
using Common.Events;
using Common.GatedEvents;
using Device_Modbus;
using Essentium3D.Internal.Domain.Enums;
using Interface_Modbus;
using System.Diagnostics;

namespace Device_Modbus_Sensor
{
    public enum ErrorCodes
    {
        PlaceHolder = 12000,
        WarningLevel = 12001,
        ShutdownLevel = 12002,
    }

    public class ModbusSensor : ModelBase
    {
        private enum eStatusLevel { Normal, Warning, Shutdown };

        private IModbus Sensor;
        private ModbusSensorSettings Settings;
        private ModelNames ModelName;
        public bool IsConnected => Sensor != null ? Sensor.IsConnected : false;

        public ModbusSensor(ModelNames modelName, string configFile) : base(modelName.ToString())
        {
            ModelName = modelName;
            Settings = ModbusSensorSettings.Load(configFile);

            GatedEventBase.Subscribe(CommonEvents.SoftInit, SoftInitHandler);
            GatedEventBase.Subscribe(CommonEvents.Connect, ConnectHandler);
            GatedEventBase.Subscribe(CommonEvents.PrinterState, PrinterStateHandler);
            GatedEventBase.Subscribe(CommonEvents.Disconnect, DisconnectHandler);
            GatedEventBase.Subscribe(CommonEvents.IsAborted, IsAbortedHandler);
            GatedEventBase.Subscribe(CommonEvents.Terminate, TerminateHandler);
        }

        private void SoftInitHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            ConnectHandler(Sender, ThisEvent, Args);
            if (IsConnected)
                InitSensor();
        }

        /// <summary>
        /// Initialize sensor as appropriate for a particular sensor
        /// 
        /// Override in descendant
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual void InitSensor()
        {
        }

        private Timer MonitorTimer;

        private void ConnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            if (Sensor != null)
            {
                Sensor.Disconnect();
            }

            Sensor = new Modbus(RaiseHseEvent, Settings.ModBus);
            Sensor.Connect();

            MonitorTimer = new Timer(Monitor, null, Settings.Interval, Settings.Interval);
        }

        /// <summary>
        /// Measure sample and return result
        /// 
        /// Override in descendant
        /// 
        /// </summary>
        /// <returns></returns>
        protected virtual double MeasureSample()    
        {
            return 0;
        }

        private double LastValue;
        private eStatusLevel StatusLevel = eStatusLevel.Normal;
        private Stopwatch TimeAboveLevel = new Stopwatch();
        private void Monitor(object? obj)
        {
            LastValue = MeasureSample();

            if (LastValue >= Settings.ShutDownHighLevel)
            {
                if (StatusLevel != eStatusLevel.Shutdown)
                {
                    StatusLevel = eStatusLevel.Shutdown;
                    TimeAboveLevel.Reset();
                    TimeAboveLevel.Start();
                }
                var TimeLeft = Settings.ShutdownTime - TimeAboveLevel.ElapsedMilliseconds;
                if (TimeLeft > 0)
                {
                    var msg = $"{Settings.MeasuredQuantity} level, {LastValue:F3} {Settings.MeasurementUnits}, is above shutdown level of {Settings.ShutDownHighLevel} {Settings.MeasurementUnits}. Shutting down in {TimeLeft / 1000.0:F1} seconds.";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.ShutdownLevel, ModelName, msg));
                }
                else
                {
                    var msg = $"{Settings.MeasuredQuantity} level, {LastValue:F3} {Settings.MeasurementUnits}, is above shutdown level of {Settings.ShutDownHighLevel} {Settings.MeasurementUnits}, shutting down";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.ShutdownLevel, ModelName, msg));
                }
            }
            else if (LastValue >= Settings.WarningHighLevel)
            {
                if (StatusLevel == eStatusLevel.Normal)
                {
                    TimeAboveLevel.Reset();
                    TimeAboveLevel.Start();
                }
                else if (StatusLevel == eStatusLevel.Shutdown)
                {
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.ResolveError, (uint)ErrorCodes.ShutdownLevel, ModelName, ""));
                    var msg = $"{Settings.MeasuredQuantity} level, {LastValue:F3} {Settings.MeasurementUnits}, is above warning level of {Settings.WarningHighLevel} {Settings.MeasurementUnits}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.WarningLevel, ModelName, msg));
                }
                StatusLevel = eStatusLevel.Warning;

                var TimeLeft = Settings.WarningTime - TimeAboveLevel.ElapsedMilliseconds;
                if (TimeLeft <= 0)
                {
                    var msg = $"{Settings.MeasuredQuantity} level, {LastValue:F3} {Settings.MeasurementUnits}, is above warning level of {Settings.WarningHighLevel} {Settings.MeasurementUnits}";
                    RaiseHseEvent(new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.WarningLevel, ModelName, msg));
                }
                else
                {
                    Logger.WriteDebug($"{Settings.MeasuredQuantity} level, {LastValue:F3} {Settings.MeasurementUnits}, is above warning level of {Settings.WarningHighLevel} {Settings.MeasurementUnits}");
                }
            }
            else                                                    // At or back to normal level                        
            {
                switch (StatusLevel)
                {
                    case eStatusLevel.Warning:
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.ResolveError, (uint)ErrorCodes.WarningLevel, ModelName, ""));
                        StatusLevel = eStatusLevel.Normal;
                        TimeAboveLevel.Stop();
                        break;
                    case eStatusLevel.Shutdown:
                        RaiseHseEvent(new HseEventArgs(ErrorSeverity.ResolveError, (uint)ErrorCodes.ShutdownLevel, ModelName, ""));
                        StatusLevel = eStatusLevel.Normal;
                        TimeAboveLevel.Stop();
                        break;
                    case eStatusLevel.Normal:
                    default:
                        break;
                }
            }
        }

        private MainState State;
        private void PrinterStateHandler(IDescribe Sender, GatedEventBase ThisEvent, PrinterStateArgs Args)
        {
            State = Args.PrinterState;
        }

        private void DisconnectHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Dispose();
        }

        private bool IsAborted;
        private void IsAbortedHandler(IDescribe Sender, GatedEventBase ThisEvent, BoolArgs Args)
        {
            IsAborted = Args.B;
        }

        private bool Terminating = false;
        private void TerminateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {
            Terminating = true;
        }

        protected override void Dispose(bool Disposing)
        {
            if (Sensor != null)
            {
                if (MonitorTimer != null)
                {
                    MonitorTimer.Dispose();
                    MonitorTimer = null;
                    Thread.Sleep(Settings.Interval);                // Make sure we don't have any more in queue before we disconnect
                }
                Sensor.Disconnect();
                Sensor = null;
            }
        }
    }
}
