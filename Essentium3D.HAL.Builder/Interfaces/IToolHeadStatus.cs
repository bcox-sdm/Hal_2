using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Features;

namespace Essentium3D.HAL.Builder.Products.HSE_Components
{
    public interface IToolHeadStatus
    {
        IStatusItem PositionZ { get; }

        IStatusItem PositionX { get; }

        IStatusItem PositionY { get; }

        IStatusItem PositionE { get; }

        IStatusItem VelX { get; }

        IStatusItem VelY { get; }

        IStatusItem Speed { get; }

        IStatusItem HTemperature { get; }

        IStatusItem HTargetTemperature { get; }

        IStatusItem HEnable { get; }

        IStatusItem PartFanDuty { get; }

        IStatusItem PartFanEnable { get; }

        IStatusItem TouchSensor { get; }

        IStatusItem ECurrent { get; }

        IStatusItem HCurrent { get; }
        IStatusItem HomingStatX { get; }
        IStatusItem HomingStatY { get; }
        IStatusItem HomingStatZ { get; }
        IStatusItem HozzleSafety { get; }
        IStatusItem VelZ { get; }
        IStatusItem VelE { get; }
    }
}
