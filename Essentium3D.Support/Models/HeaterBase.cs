using Common;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class HeaterBase : DeviceBase, IHeater
    {
        public double Setpoint { get => GetSetpoint(); set => SetSetpoint(value); }
        public bool Enable { get => GetEnabled(); set => SetEnable(value); }
        public double Temperature { get => GetTemperature(); }

        protected abstract double GetSetpoint();
        protected abstract void SetSetpoint(double targetTemperature);
        protected abstract bool GetEnabled();
        protected abstract void SetEnable(bool enabled);
        protected abstract double GetTemperature();
    }
}


