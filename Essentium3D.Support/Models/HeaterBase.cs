using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common.GatedEvents;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class HeaterBase : IHeater, IDescribe
    {
        public double Setpoint { get => GetSetpoint(); set => SetSetpoint(value); }
        public bool Enable { get => GetEnabled(); set => SetEnabled(value); }
        public double Temperature { get => GetTemperature(); }

        protected abstract double GetSetpoint();
        protected abstract void SetSetpoint(double targetTemperature);
        protected abstract bool GetEnabled();
        protected abstract void SetEnabled(bool enabled);
        protected abstract double GetTemperature();

        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "")
        {
            return GetType().ToString();
        }

        #endregion IDescribe

    }
}


