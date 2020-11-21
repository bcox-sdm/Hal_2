namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IMiscStatus : IStatus
    {
        IStatusItem<bool> CalibrationSensor { get; }
    }
}