using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse240.Settings;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IAutoFilamentSwap
    {
        AutoFilamentFeederSettings AutoFilamentFeederSettings { get; }
        FilamentSwapSettings FilamentSwapSettings { get; }

        bool CanisterLoad(Feeder canisterNum, string canisterMaterial);
        bool CanisterUnload(Feeder canisterNum, string canisterMaterial);
        bool FillamentSwap(Feeder activeCanBeforeSwap);
        void SendMessagetoClearCore(string msg);
    }
}
