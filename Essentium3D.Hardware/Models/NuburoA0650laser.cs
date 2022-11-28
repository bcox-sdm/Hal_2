using Essentium3D.Hardware.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hardware.Models
{
    public abstract class NuburoA0650laser : ILaser
    {
        public abstract bool GasValveOpen { get; set; }
        public abstract bool IsEnabled { get; }

        uint _powerOverride = 100;
        /// <summary>
        /// In percentage, default = 100, max = 200, min = 10
        /// </summary>
        public uint PowerOverride {
            get => _powerOverride;
            set { 
                _powerOverride = Math.Min(200, value);
                _powerOverride = Math.Max(10, _powerOverride);
            }
        }

        /// <summary>
        /// Min Laser Power in Volts
        /// </summary>
        public int MinVoltage { get; set; } = 0;
        /// <summary>
        /// Max Laser Power in Volts
        /// </summary>
        public int MaxVoltage { get; set; } = 10;

        public abstract bool GetWarningSignal();
        public abstract bool GetErrorSignal();
        public abstract bool GetLaserStatus();

        public abstract void Disable();

        public abstract void Enable();

        public abstract void SetPower(int power);

        public abstract void StartAiming();

        public abstract void StartLaser();

        public abstract void StopAiming();

        public abstract void StopLaser();

        public abstract void Abort();
    }
}
