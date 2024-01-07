namespace Essentium3D.Hse.Interfaces.Settings
{
    public interface ICalibrationSettings
    {
        double FlatButtonDiameter { get; set; }
        double FlatIncrement { get; set; }
        int FlatNumberOfPoints { get; set; }
        double MinZ { get; set; }
        double RoutineXYSpeed { get; set; }
        double RoutineZSpeed { get; set; }
        double SafeDistance { get; set; }
        double ProbeDistance { get; set; }
        double ButtonHeight { get; set; }

    }
}