namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IHse240Peripherals : IPeripheralsBase, ICalibrationSensorHse, IAutoFilamentSwap240, ISwapAxis
    {
        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }
    }
}