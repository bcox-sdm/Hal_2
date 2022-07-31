using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Support.Models;

namespace Essentium3D.Hardware.Models
{
    public abstract class PwmIoDeviceBase : PwmDeviceBase
    {
        private static int _boardAddress = 1;
        private SerialPwmDeviceV1 _device;
        private PWMChannel _channel;

        public PwmIoDeviceBase(PWMChannel channel, int frequency) : base(frequency)
        {
            _device = SerialPwmDeviceV1.Instance;
            _channel = channel;
        }

        public T Initialize<T>(double dutyCycle, bool enable) where T : PwmIoDeviceBase
        {
            return Initialize<T>(Frequency, dutyCycle, enable) as T;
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

        public PwmIoDeviceBase Initialize(double dutyCycle, bool enable)
        {
            return Initialize(Frequency, dutyCycle, enable);
        }

        protected override double GetDutyCycle()
        {
            return _device.GetPWMChannelDutyCycle(_channel, _boardAddress);
        }

        protected override void SetDutyCycle(double dutyCycle)
        {
            _device.SetPWMChannelDutyCycle(_channel, dutyCycle, _boardAddress);
        }

        protected override bool GetEnable()
        {
            return _device.GetPWMChannelEnable(_channel, _boardAddress);
        }

        protected override void SetEnable(bool enable)
        {
            _device.SetPWMChannelEnable(_channel, enable, _boardAddress);
        }

        protected override int GetFrequency()
        {
            return _device.GetPWMChannelFrequency(_channel, _boardAddress);
        }

        protected override void SetFrequency(int value)
        {
            _device.SetPWMChannelFrequency(_channel, value, _boardAddress);
        }

    }
}