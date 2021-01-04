using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IToolHeadStatus : IStatus
    {
        IStatusItem<double> PositionZ { get; }

        IStatusItem<double> PositionX { get; }

        IStatusItem<double> PositionY { get; }

        IStatusItem<double> PositionE { get; }

        IStatusItem<double> VelX { get; }

        IStatusItem<double> VelY { get; }

        IStatusItem<double> Speed { get; }

        IStatusItem<double> HTemperature { get; }

        IStatusItem<double> HTargetTemperature { get; }

        IStatusItem<ON_OFF> HEnable { get; }

        IStatusItem<int> PartFanDuty { get; }

        IStatusItem<ON_OFF> PartFanEnable { get; }

        IStatusItem<bool> TouchSensor { get; }

        IStatusItem<double> ECurrent { get; }

        IStatusItem<double> HCurrent { get; }

        IStatusItem<HomingStatType> HomingStatX { get; }

        IStatusItem<HomingStatType> HomingStatY { get; }

        IStatusItem<HomingStatType> HomingStatZ { get; }

        IStatusItem<bool> HozzleSafety { get; }

        IStatusItem<double> VelZ { get; }

        IStatusItem<double> VelE { get; }
    }
}
