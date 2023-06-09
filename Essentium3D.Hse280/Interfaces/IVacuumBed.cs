using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse280.Interfaces
{
    public interface IVacuumBed
    {


        /// <summary>
        /// Controls the Vacuum Bed Pump
        /// </summary>
        IDigitalOutput VacuumBed { get; set; }

        /// <summary>
        /// Sensor for pressure issues
        /// </summary>
        IDigitalInput PressureAlarm { get; }
    }
}
