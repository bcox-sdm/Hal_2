using CommonNet6.Interfaces;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Interfaces.Monitors
{
    public interface IHSEToolStatus : IToolStatus
    {

        IStatusItem<double> PositionE { get; }

        IStatusItem<double> HTemperature { get; }

        IStatusItem<double> HTargetTemperature { get; }

        IStatusItem<ON_OFF> HEnable { get; }

        IStatusItem<bool> TouchSensor { get; }

        IStatusItem<double> ECurrent { get; }

        IStatusItem<double> HCurrent { get; }

        IStatusItem<double> VelE { get; }
        IStatusItem<double> KValue { get; }

    }
}
