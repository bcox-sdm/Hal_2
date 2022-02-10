using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240;

namespace Essentium3D.HAL.Builder.Interfaces
{

    public interface IHse240Peripherals : IPeripheralsBase, IBuildVolumeLights, IMcodeStatus, ICalibrationSensor, IAutoFilamentSwap
    {
        IMcodeStatus McodeStatus { get; }

        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }


    }

    public interface IDualExtrusionHead
    {
        void StartDither();
        void StopDither();
    }

    public interface IAutoFilamentSwap
    {
        CanisterParametersType CanisterParameters { get; }
        FilamentSwapParametersType FilamentSwapParameters { get;}

        bool CanisterLoad(int canisterNum, string canisterMaterial);
        bool CanisterUnload(int canisterNum, string canisterMaterial);
        bool FillamentSwap(int activeCanBeforeSwap);
        void SendMessagetoClearCore(string msg);
    }
}