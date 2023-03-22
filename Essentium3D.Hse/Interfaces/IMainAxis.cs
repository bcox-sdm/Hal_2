namespace Essentium3D.Hse.Interfaces
{
    public interface IMainAxis : IAxis
    {
        double HomePosition { get; set; }
        double MaxPositionLimit { get; }
        double MinPositionLimit { get; }
        bool IsCommutated { get; }

        void StartMaxLimitRoutine();
        bool GetMaxLimitRoutineStatus();
        double GetMaxLimitSample();

    }
}