using Essentium3D.Framework.ModelLibrary.Printer.Interface;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Peripherals;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.Peripherals.LL.SerialFan;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse240.Interfaces
{
    public interface IHse240Peripherals : IPeripherals, ICalibrationSensor, IAutoFilamentSwap, IDexToolhead,
                                          ISafetyDoor, IWipeStation, IHeatedChamber, IHeatedBed//, IVacuumBed//, IIOBoardHandler
    {

        // Move to IOBoard Interface
        SafetyStatus SafetyStatus { get; } //IOBoard Property needs to move to IOBoard Interface
        IOBoardStatus IOBoardStatus { get; } //IOBoard Property needs to move to IOBoard Interface

        SerialFanDevice InterfaceBoard { get; }

        void InitializePwmBoard();

        // TODO: JM: Move to Base after refactoring StatusHandler
        // IStatusItem<LoggerState> LoggerState { get; }

    }
}