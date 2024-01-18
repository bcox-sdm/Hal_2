namespace Essentium3D.Hse.Interfaces.Settings
{
    public interface IBedSettings
    {
        //double HomePosition { get; set; }
        int HomeWait { get; set; }
        double MinPositionOnNonPrint { get; set; }
        double MinPositionOnPrint { get; set; }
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
        double TouchSlowSpeed { get; set; }
        double HomePositionNominal { get; set; }
        double HomePositionTolerance { get; set; }

    }
}
