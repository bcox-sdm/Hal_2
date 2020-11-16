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
        IStatusItem PositionX { get; }

        IStatusItem PositionY { get; }

        IStatusItem PositionZ { get; }

        IStatusItem PositionE { get; }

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

        void FormatData();
    }
}
