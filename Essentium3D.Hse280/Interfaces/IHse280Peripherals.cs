using Essentium3D.Hse.Interfaces.Features;
using Essentium3D.Hse.Interfaces.Peripherals;

namespace Essentium3D.Hse280.Interfaces
{
    public interface IHse280Peripherals : IDataLogger, ISynchronizedBed, IVacuumBed, IBuildVolumeLights, ICalibrationSensor, ISafetyRelay
    {

    }
}