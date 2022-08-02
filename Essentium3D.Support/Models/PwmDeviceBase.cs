using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class PwmDeviceBase : IPwmDevice
    {
        public double DutyCycle { get => GetDutyCycle(); set => SetDutyCycle(value); }
        public bool Enable { get => GetEnable(); set => SetEnable(value); }
        public int Frequency { get => GetFrequency(); set => SetFrequency(value); }

        public PwmDeviceBase()
        {
                                                                                                                                                                                                                                                                                                                                                                                
        }

        protected abstract bool GetEnable();
        protected abstract void SetEnable(bool enable);
        protected abstract double GetDutyCycle();
        protected abstract void SetDutyCycle(double dutyCycle);
        protected abstract int GetFrequency();
        protected abstract void SetFrequency(int value);
    }
}