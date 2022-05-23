namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBedSettingsHse
    {
        //double HomePosition { get; set; }
        int HomeWait { get; set; }
        //double MaxLimit { get; set; }
        double MaxLimOffset { get; set; }
        double MaxOffsetCompensationLimit { get; set; }
       // double MinLimit { get; set; }
        double MinZ { get; set; }
        double[] RoughTouchPosition { get; set; }
        double RoutineXYSpeed { get; set; }
        double RoutineZSpeed { get; set; }
        double SafeDistance { get; set; }
        double TouchFastSpeed { get; set; }
        double TouchLowSpeed { get; set; }
    }
}
