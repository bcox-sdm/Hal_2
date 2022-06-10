using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse240.Enumerations;
using Essentium3D.Hse240.Settings;

namespace Essentium3D.Hse240.Interfaces
{
    public interface ISwapAxis
    {
        SwapSettings SwapSettings { get; }

        void SetSwapAxisParameters();
        void SetToolhead(ToolHeadId toolHeadID, ToolheadMode mode);

        void StartDither(ToolHeadId toolHeadID);
        void StopDither();

    }
}
