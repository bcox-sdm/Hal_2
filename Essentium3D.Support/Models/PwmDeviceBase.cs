using Common.GatedEvents;
using CommonApp;
using Essentium3D.Support.Interfaces;
using System.Linq;

namespace Essentium3D.Support.Models
{
    public abstract class PwmDeviceBase : IPwmDevice, IDescribe
    {
        public double DutyCycle { get => GetDutyCycle(); set => SetDutyCycle(value); }
        public bool Enable { get => GetEnable(); set => SetEnable(value); }
        public int Frequency { get => GetFrequency(); set => SetFrequency(value); }

        protected GatedEventWithArgs<IntArgs> FrequencyEvent;
        protected GatedEventWithArgs<DoubleArgs> DutyCycleEvent;
        protected GatedEventWithArgs<BoolArgs> EnableEvent;
        private string Name = "";

        public PwmDeviceBase()
        {
        }

        protected abstract bool GetEnable();
        protected abstract void SetEnable(bool enable);
        protected abstract double GetDutyCycle();
        protected abstract void SetDutyCycle(double dutyCycle);
        protected abstract int GetFrequency();
        protected abstract void SetFrequency(int value);

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "")
        {
            if (Name == "")
            {
                int pos = DutyCycleEvent.Name.IndexOf("DutyCycle");
                if (pos < 0)
                    Name = DutyCycleEvent.Name;
                else
                    Name = DutyCycleEvent.Name.Substring(0, pos);   // Remove DutyCycle part of event name if it exists
            }
            return Name;
        }

        #endregion IDescribe
    }
}