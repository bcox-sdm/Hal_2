using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IPeripheralsBase
    {
        // Interfaces common for all products
        // JJF -- Consider finding a better home for these parameters. Are they really peripherals?
        IStatusItem<LoggerState> LoggerState { get; }
        IMcodeStatus McodeStatus { get; }
    }
}