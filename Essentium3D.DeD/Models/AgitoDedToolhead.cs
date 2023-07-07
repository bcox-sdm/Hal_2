using Essentium3D.Agito.Core;
using Essentium3D.DeD.Interfaces;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models
{
    public class AgitoDedToolhead : AgitoToolheadBase
    {
        public new IToolheadDeDSettings Settings { get; protected set; }

        public AgitoDedToolhead(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IToolheadSettings toolHeadConfig) : base(axes, extruder, heater, toolHeadConfig)
        {
            Settings = base.Settings as IToolheadDeDSettings;
        }

        public override void ConfigureRTD()
        {
            RTD_101.Gain = Settings.GainRTD[0];
            RTD_101.Offset = Settings.OffsetRTD[0];
        }
    }
}
