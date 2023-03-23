namespace Essentium3D.Hse.Interfaces
{
    public interface IMainAxis : IAxis
    {
        double GetMaxLimitSample { get; }
        double HomePosition { get; set; }
        double MaxPositionLimit { get; }
        double MinPositionLimit { get; }
        bool GetMaxLimitRoutineStatus { get; }
        bool IsCommutated { get; }

        void StartMaxLimitRoutine();

    }
}