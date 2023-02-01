using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IHse240Peripherals : IPeripherals, ICalibrationSensor, IAutoFilamentSwap, ISwapAxis
    {
        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }
    }
}