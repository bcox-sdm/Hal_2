using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hardware.Interfaces
{
    public interface ILaser
    {
        bool GasValveOpen { get; set; }
        bool IsEnabled { get; }

        uint PowerOverride { get; set; }
        /// <summary>
        /// Enable Unit
        /// </summary>
        void Enable();
        /// <summary>
        /// Disable Unit
        /// </summary>
        void Disable();

        /// <summary>
        /// Sets laser power <paramref name="power"/>
        /// </summary>
        /// <param name="power"> 0 -100%</param>
        void SetPower(int power);
        /// <summary>
        /// Start Laser
        /// </summary>
        void StartLaser();
        /// <summary>
        /// Stop Laser
        /// </summary>
        void StopLaser();
        /// <summary>
        /// Start Aiming safe laser pointer
        /// </summary>
        void StartAiming();

        /// <summary>
        /// Stop Aiming safe laser pointer
        /// </summary>
        void StopAiming();


        bool GetWarningSignal();
        bool GetErrorSignal();
        bool GetLaserStatus();
        void Abort();
    }
}
