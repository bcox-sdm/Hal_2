using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Interfaces
{
    public interface IPeripheralsBaseHse
    {
        // Interfaces common for all products
        // JJF -- Consider finding a better home for these parameters. Are they really peripherals?
        IStatusItemHse<LoggerState> LoggerState { get; }
    }
}