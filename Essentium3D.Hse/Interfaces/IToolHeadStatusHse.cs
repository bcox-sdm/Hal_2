using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Interfaces
{
    public interface IToolHeadStatusHse : IStatusHse
    {
        IStatusItemHse<double> PositionZ { get; }

        IStatusItemHse<double> PositionX { get; }

        IStatusItemHse<double> PositionY { get; }

        IStatusItemHse<double> PositionE { get; }

        IStatusItemHse<double> VelX { get; }

        IStatusItemHse<double> VelY { get; }

        IStatusItemHse<double> Speed { get; }

        IStatusItemHse<double> HTemperature { get; }

        IStatusItemHse<double> HTargetTemperature { get; }

        IStatusItemHse<ON_OFF> HEnable { get; }

        IStatusItemHse<int> PartFanDuty { get; }

        IStatusItemHse<ON_OFF> PartFanEnable { get; }

        IStatusItemHse<bool> TouchSensor { get; }

        IStatusItemHse<double> ECurrent { get; }

        IStatusItemHse<double> HCurrent { get; }

        IStatusItemHse<HomingStatType> HomingStatX { get; }

        IStatusItemHse<HomingStatType> HomingStatY { get; }

        IStatusItemHse<HomingStatType> HomingStatZ { get; }

        IStatusItemHse<double> VelZ { get; }

        IStatusItemHse<double> VelE { get; }
        IStatusItemHse<double> KValue { get; }

    }
}
