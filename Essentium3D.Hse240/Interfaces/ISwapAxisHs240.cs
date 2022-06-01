using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse240.Settings;

namespace Essentium3D.Hse240.Interfaces
{
    public interface ISwapAxisHs240
    {
        SwapSettings240 SwapSettings { get; }

        void SetSwapAxisParameters();
        void SetToolhead(HSE_ToolHeadID toolHeadID, ToolHeadMode240 mode);

        void StartDither(HSE_ToolHeadID toolHeadID);
        void StopDither();

    }
}
