using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Interfaces
{
    public interface IPeripherals
    {
        // Interfaces common for all products
        // JJF -- Consider finding a better home for these parameters. Are they really peripherals?
        IStatusItem<LoggerState> LoggerState { get; }
    }
}