using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IHse240Peripherals : IPeripheralsBaseHse, ICalibrationSensorHse, IAutoFilamentSwap240, ISwapAxisHs240
    {
        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }
    }
}