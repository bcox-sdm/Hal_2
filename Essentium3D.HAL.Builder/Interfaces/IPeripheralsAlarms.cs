using Essentium3D.HAL.Builder.Interfaces.Peripherals;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IPeripheralsAlarms : IStatus, IAlarm
    {
        IStatusItem<bool> PressureSensor { get; }
        IStatusItem<bool> VacuumBed { get; }
    }
}