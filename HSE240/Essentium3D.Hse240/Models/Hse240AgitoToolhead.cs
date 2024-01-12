using Essentium3D.Agito.Core;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse240.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class Hse240AgitoToolhead : HseToolheadBase
    {
        public new IToolhead240Settings Settings { get; protected set; }

        public Hse240AgitoToolhead(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IHseToolheadSettings toolHeadConfig) : base(axes, extruder, heater, toolHeadConfig)
        {
            Settings = base.Settings as IToolhead240Settings;
        }

        public override void ConfigureRTD()
        {
            RTD_101.Gain = Settings.GainRTD[0];
            RTD_101.Offset = Settings.OffsetRTD[0];
        }
    }
}
