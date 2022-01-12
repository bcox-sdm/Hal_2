using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces.Peripherals;

namespace Essentium3D.HAL.Builder.Interfaces
{

    public interface IHse240Peripherals : IPeripheralsBase, IBuildVolumeLights, IMcodeStatus, ICalibrationSensor, IVacuumBed
    {
        IMcodeStatus McodeStatus { get; }

        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }
        bool CanisterLoad(int canisterNum, string canisterMaterial);
        bool CanisterUnload(int canisterNum, string canisterMaterial);
        bool FillamentSwap(int activeCanBeforeSwap);
        void SendMessagetoClearCore(string msg);
    }

    public interface IDualExtrusionHead
    {
        void StartDither();
        void StopDither();
    }
}