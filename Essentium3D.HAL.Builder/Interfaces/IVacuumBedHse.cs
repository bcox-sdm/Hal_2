using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces
{
    public interface IVacuumBedHse
    {

        IStatusItemHse<bool> PressureSensorStatus { get; }
        IStatusItemHse<bool> VacuumBedStatus { get; }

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
