using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Settings;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAutoFilamentSwap
    {
        AutoFilamentFeederSettings240 AutoFilamentFeederSettings { get; }
        FilamentSwapSettings240 FilamentSwapSettings { get; }

        bool CanisterLoad(Feeder canisterNum, string canisterMaterial);
        bool CanisterUnload(Feeder canisterNum, string canisterMaterial);
        bool FillamentSwap(Feeder activeCanBeforeSwap);
        void SendMessagetoClearCore(string msg);
    }
}
