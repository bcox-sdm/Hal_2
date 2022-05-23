namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IPeripheralsAlarms : IStatus, IAlarmHse
    {
        IStatusItem<bool> PressureSensor { get; }
        IStatusItem<bool> VacuumBed { get; }
    }
}