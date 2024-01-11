using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse280.Interfaces
{
    public interface IHse280Peripherals : IDataLogger, ISynchronizedBed, IVacuumBed, IBuildVolumeLights, ICalibrationSensor, ISafetyRelay
    {

    }
}