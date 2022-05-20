namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IHse240Peripherals : IPeripheralsBase, ICalibrationSensor, IAutoFilamentSwap, ISwapAxis
    {
        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }
    }
}