using Essentium3D.Agito.Core;
using Essentium3D.HAL.Models;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse240.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class AgitoToolhead240 : AgitoToolheadBase
    {
        public new IToolHead240Settings Settings { get; protected set; }

        public AgitoToolhead240(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, SlowPWM partFan, IToolHeadSettingsHse toolHeadConfig) : base(axes, extruder, heater, partFan, toolHeadConfig)
        {
            Settings = base.Settings as IToolHead240Settings;
        }

        public override void ConfigureRTD()
        {
            RTD_101.Gain = Settings.GainRTD[0];
            RTD_101.Offset = Settings.OffsetRTD[0];
        }
    }
}
