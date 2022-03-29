using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Settings;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ISwapAxis
    {
        SwapSettings240 SwapSettings { get; }
        ISwapAxisStatus SwapAxisStatus { get; set; }

        void SetSwapAxisParameters();
        void SetToolhead(HSE_ToolHeadID toolHeadID, ToolHeadMode mode);

        void StartDither(HSE_ToolHeadID toolHeadID);
        void StopDither();

    }
}
