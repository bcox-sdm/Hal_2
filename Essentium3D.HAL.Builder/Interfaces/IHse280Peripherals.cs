using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse280.Interfaces
{
    public interface IHse280Peripherals : IPeripheralsBaseHse, ISynchronizedBedHse280, IVacuumBedHse, IBuildVolumeLightsHse, ICalibrationSensorHse
    {

    }
}