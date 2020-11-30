using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IBedStatus : IStatus
    {
        IStatusItem<bool> IsSynchronized { get; }
        IStatusItem<HomingStatType> HomingStatZ3 { get; }
        IStatusItem<HomingStatType> HomingStatZ2 { get; }
        IStatusItem<double> PositionZ3 { get; }
        IStatusItem<double> PositionZ2 { get; }
    }
}
