using CommonNet6.Interfaces;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Monitors;

namespace Essentium3D.Hse280.Interfaces
{
    public interface ISyncBedStatus : IStatus
    {
        IStatusItem<HomingStatType> HomingStatZ3 { get; }
        IStatusItem<HomingStatType> HomingStatZ2 { get; }
        IStatusItem<double> PositionZ3 { get; }
        IStatusItem<double> PositionZ2 { get; }
    }
}
