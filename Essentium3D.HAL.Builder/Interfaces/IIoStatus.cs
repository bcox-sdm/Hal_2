namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IIoStatus
    {
        IStatusItem<bool> CalibrationSensor { get; }
        
        IStatusItem<bool> BuildVolumeLights1 { get; }
        
        IStatusItem<bool> BuildVolumeLights2 { get; }
    }
}