namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ICalibrationSettingsHse
    {
        double FlatButtonDiameter { get; set; }
        double FlatIncrement { get; set; }
        int FlatNumberOfPoints { get; set; }
        double MinZ { get; set; }
        double RoutineXYSpeed { get; set; }
        double RoutineZSpeed { get; set; }
        double SafeDistance { get; set; }
    }
}