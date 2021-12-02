using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IHse280Peripherals : IPeripheralsBase, ISynchronizedBed, IVacuumBed, IBuildVolumeLights, ICalibrationSensor
    {
        // TODO: JM: Move to Base after refactoring StatusHandler
        IStatusItem<LoggerState> LoggerState { get; }
        IMcodeStatus McodeStatus { get; }
    }
}