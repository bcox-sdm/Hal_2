using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Interfaces
{
    public interface ICalibrationSensorHse
    {
        // Peripherals are all going to machine specific Interfaces
        /// <summary>
        /// Sensor used to calibrate X,Y,Z Toolhead offset
        /// </summary>
        IDigitalInput CalibrationSensor { get; }

        /// <summary>
        /// Monitoring variable
        /// </summary>
        IStatusItemHse<bool> CalibrationSensorStatus { get; }

    }
}