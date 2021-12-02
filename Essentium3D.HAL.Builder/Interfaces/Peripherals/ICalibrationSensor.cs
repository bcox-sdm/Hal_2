using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;

namespace Essentium3D.HAL.Builder.Interfaces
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
        IStatusItem<bool> CalibrationSensorStatus { get;}

    }
}