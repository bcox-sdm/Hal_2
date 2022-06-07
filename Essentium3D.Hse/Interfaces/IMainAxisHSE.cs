namespace Essentium3D.Hse.Interfaces
{
    public interface IMainAxisHSE : IAxisHSE
    {
        double HomePosition { get; set; }
        double MaxPositionLimit { get; }
        double MinPositionLimit { get; }
        bool IsCommutated { get; }

    }
}