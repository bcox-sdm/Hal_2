using CommonNet6.Interfaces;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IToolStatus : IStatus
    {
        IStatusItem<double> PositionZ { get; }

        IStatusItem<double> PositionX { get; }

        IStatusItem<double> PositionY { get; }

        IStatusItem<double> VelX { get; }

        IStatusItem<double> VelY { get; }

        IStatusItem<double> Speed { get; }

        IStatusItem<HomingStatType> HomingStatX { get; }

        IStatusItem<HomingStatType> HomingStatY { get; }

        IStatusItem<HomingStatType> HomingStatZ { get; }

        IStatusItem<double> VelZ { get; }

    }
}
