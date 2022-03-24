using Essentium3D.Support.Interfaces;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IVacuumBed
    {

        IStatusItem<bool> PressureSensorStatus { get; }
        IStatusItem<bool> VacuumBedStatus { get; }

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
