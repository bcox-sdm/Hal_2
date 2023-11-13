using Common.Events;
using Common.GatedEvents;
using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Support.Models;

using System;

namespace Essentium3D.Hardware.Models
{
    public abstract class PwmIoDeviceBase : PwmDeviceBase
    {
        private static int _boardAddress = 1;
        private SerialPwmDeviceV1 _device;
        private PWMChannel _channel;

        public PwmIoDeviceBase(PWMChannel channel)
        {
            _device = SerialPwmDeviceV1.Instance;
            _channel = channel;
        }

        public T Initialize<T>(int frequency, double dutyCycle, bool enable) where T : PwmIoDeviceBase
        {
            return Initialize(frequency, dutyCycle, enable) as T;
        }

        public PwmIoDeviceBase Initialize(int frequency, double dutyCycle, bool enable)
        {
            _device.SetGlobalEnable(true, _boardAddress);
            
            Frequency = frequency;
            DutyCycle = dutyCycle;
            Enable = enable;

            return this;
        }

        protected override double GetDutyCycle()
        {
            return _device.GetPWMChannelDutyCycle(_channel, _boardAddress);
        }

        private double LastDutyCycle = -1;

        /// <summary>
        /// The IF board can set the Duty Cycle only when the individual PWM channel is enabled.
        /// </summary>
        /// <param name="dutyCycle"></param>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        protected override void SetDutyCycle(double dutyCycle)
        {
            if (dutyCycle > 100 || dutyCycle < 0)
            {
                throw new ArgumentOutOfRangeException($"Duty cycle of {dutyCycle} is out of bounds.");
            }

            //Update status
            if (dutyCycle != LastDutyCycle && _device.IsConnected())
            {
                
                _device.SetPWMChannelDutyCycle(_channel, dutyCycle, _boardAddress);

                var current = GetDutyCycle();
                if (LastDutyCycle != current)
                {
                    LastDutyCycle = current;
                    CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, DutyCycleEvent, new DoubleArgs() { D = LastDutyCycle }));
                }
            }
        }

        protected override bool GetEnable()
        {
            return _device.GetPWMChannelEnable(_channel, _boardAddress);
        }

        private bool LastEnable = false;
        protected override void SetEnable(bool enable)
        {

            //Update status
            if ((enable != LastEnable) && _device.IsConnected())
            {
                _device.SetPWMChannelEnable(_channel, enable, _boardAddress);

                var current = GetEnable();
                if(LastEnable != current)
                {
                    LastEnable = current;
                    CommonEvents.Processor.AddTask(new TaskEvent<BoolArgs>(this, EnableEvent, new BoolArgs() { B = LastEnable }));
                }
            }
        }

        protected override int GetFrequency()
        {
            return _device.GetPWMChannelFrequency(_channel, _boardAddress);
        }

        private int LastFrequency = -1;
        protected override void SetFrequency(int value)
        {
            if (value != LastFrequency && _device.IsConnected())
            {
                _device.SetPWMChannelFrequency(_channel, value, _boardAddress);

                var current = GetFrequency();

                if(LastFrequency != current)
                {
                    LastFrequency = current;
                    CommonEvents.Processor.AddTask(new TaskEvent<IntArgs>(this, FrequencyEvent, new IntArgs() { I = LastFrequency }));
                }
            }
        }
    }
}