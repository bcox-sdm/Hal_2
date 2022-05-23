namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBedMapSettingsHse
    {
        int[] ErrMapStartIndexes { get; set; }
        int[] GridNxM { get; set; }
        double IncrementX { get; set; }
        double IncrementY { get; set; }
        double MappingGridStartY { get; set; }
        double MappingGridStartZ { get; set; }
        double MinZ { get; set; }
        double RoutineXYSpeed { get; set; }
        double RoutineZSpeed { get; set; }
        double SafeDistance { get; set; }
        double ZTopoDisipationPosition { get; set; }
    }
}
