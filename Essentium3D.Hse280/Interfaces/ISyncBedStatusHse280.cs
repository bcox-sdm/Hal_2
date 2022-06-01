using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse280.Interfaces
{
    public interface ISyncBedStatusHse280 : IStatusHse
    {
        IStatusItemHse<HomingStatType> HomingStatZ3 { get; }
        IStatusItemHse<HomingStatType> HomingStatZ2 { get; }
        IStatusItemHse<double> PositionZ3 { get; }
        IStatusItemHse<double> PositionZ2 { get; }
    }
}
