using Essentium3D.Hse.Interfaces.Monitors;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces.Peripherals
{
    public interface ICalibrationSensor
    {
        // Peripherals are all going to machine specific Interfaces
        /// <summary>
        /// Sensor used to calibrate X,Y,Z Toolhead offset
        /// </summary>
        IDigitalInput CalibrationSensor { get; }

        /// <summary>
        /// Monitoring variable
        /// </summary>
        IStatusItem<bool> CalibrationSensorStatus { get; }

    }
}