using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Settings;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IAutoFilamentSwap
    {
        AutoFilamentFeederSettings AutofilamentFeederParameters { get; }
        FilamentSwapSettings FilamentSwapParameters { get; }

        bool CanisterLoad(Feeder canisterNum, string canisterMaterial);
        bool CanisterUnload(Feeder canisterNum, string canisterMaterial);
        bool FillamentSwap(Feeder activeCanBeforeSwap);
        void SendMessagetoClearCore(string msg);
    }
}
