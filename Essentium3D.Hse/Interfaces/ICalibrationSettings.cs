namespace Essentium3D.Hse.Interfaces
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
        double SearchDistance { get; set; }

    }
}