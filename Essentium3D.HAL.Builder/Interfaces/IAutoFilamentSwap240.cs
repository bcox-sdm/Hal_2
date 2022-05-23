using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Settings;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAutoFilamentSwap240
    {
        AutoFilamentFeederSettings240 AutoFilamentFeederSettings { get; }
        FilamentSwapSettings240 FilamentSwapSettings { get; }

        bool CanisterLoad(Feeder240 canisterNum, string canisterMaterial);
        bool CanisterUnload(Feeder240 canisterNum, string canisterMaterial);
        bool FillamentSwap(Feeder240 activeCanBeforeSwap);
        void SendMessagetoClearCore(string msg);
    }
}
