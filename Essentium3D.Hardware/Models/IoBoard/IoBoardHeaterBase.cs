using Common.GatedEvents;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Models;
using CommonApp;
using Common.Events;
using CommonApp.Events;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardHeaterBase : HeaterBase, IDescribe
    {
        #region Members

        private HeaterChannel _channel;
        private bool _enableIr2Follow;
        private IoBoardV1 _device;

        protected GatedEventWithArgs<BoolArgs> HeaterEnabledEvent;
        protected GatedEventWithArgs<DoubleArgs> HeaterSetpointEvent;
        protected GatedEventWithArgs<DoubleArgs> HeaterTemperatureEvent;

        #endregion Members

        #region Properties

        public bool IsIr2FollowEnabled => _enableIr2Follow;

        #endregion Properties

        #region Constructor

        public IoBoardHeaterBase(HeaterChannel channel, bool enableIr2Follow, GatedEventWithArgs<BoolArgs> EnabledEvent, GatedEventWithArgs<DoubleArgs> SetpointEvent, GatedEventWithArgs<DoubleArgs> TemperatureEvent)
        {
            HeaterEnabledEvent = EnabledEvent;
            HeaterSetpointEvent = SetpointEvent;
            HeaterTemperatureEvent = TemperatureEvent;
            _log = log4net.LogManager.GetLogger(Describe());

            _enableIr2Follow = enableIr2Follow;
            _device = IoBoardV1.Instance;
            _channel = channel;

            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.MonitorAction, new MonitorActionArgs(() => GetTemperature())));
        }

        #endregion Constructor

        #region Methods

        protected override bool GetEnabled()
        {
            return _device.GetHeaterEnabled(_channel);
        }

        protected override double GetSetpoint()
        {
            return _device.GetHeaterSetpoint(_channel);
        }

        private double LastTemperature = -1;
        protected override double GetTemperature()
        {
            double NewValue = _device.GetHeaterTemperature(_channel);
            if (NewValue != LastTemperature)
            {
                LastTemperature = NewValue;
                CommonEvents.Processor.AddTask(new TaskEvent(this, HeaterTemperatureEvent, new DoubleArgs() { D = NewValue }));
            }
            return NewValue;
        }

        private bool LastEnable = false;
        protected override void SetEnable(bool enable)
        {
            if (enable != LastEnable)
            {
                LastEnable = enable;
                _device.SetHeaterEnabled(_channel, enable, !_enableIr2Follow);
                CommonEvents.Processor.AddTask(new TaskEvent(this, HeaterEnabledEvent, new BoolArgs() { B = enable }));
            }
        }

        private double LastTargetTemperature = -1;
        protected override void SetSetpoint(double targetTemperature)
        {
            targetTemperature = targetTemperature < 0? 0 : targetTemperature;

            if (targetTemperature != LastTargetTemperature)
            {
                LastTargetTemperature = targetTemperature;
                _device.SetHeaterSetpoint(_channel, (ushort)targetTemperature);
                CommonEvents.Processor.AddTask(new TaskEvent(this, HeaterSetpointEvent, new DoubleArgs() { D = targetTemperature }));
            }
        }

        public void EnableIr2Follow()
        {
            _enableIr2Follow = true;
        }

        public void DisableIr2Follow()
        {
            _enableIr2Follow = false;
        }

        #endregion Methods

        #region IDescribe

        protected log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        private string Name = "";
        public string Describe(string Preface = "")
        {
            if (Name == "")
            {
                int pos = HeaterTemperatureEvent.Name.IndexOf("Temperature");
                if (pos < 0)
                    Name = HeaterTemperatureEvent.Name;
                else
                    Name = HeaterTemperatureEvent.Name.Substring(0, pos);
                                                                    // Remove Temperature part of event name if it exists
            }

            return Name;
        }

        #endregion IDescribe

    }
}