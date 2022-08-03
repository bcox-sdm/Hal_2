using Essentium3D.Agito.Core;
using Essentium3D.Hse.Models;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Support.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{
    public class AgitoToolhead : AgitoToolheadBase
    {
        public new IToolHeadSettings280 Settings { get; protected set; }
        internal IAnalogInput RTD_103 { get; private set; }

        public AgitoToolhead(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, AgitoSlowPwm partFan, IToolHeadSettings280 toolHeadConfig) : base(axes, extruder, heater, partFan, toolHeadConfig)
        {
            Settings = base.Settings as IToolHeadSettings280;
            RTD_103 = new AnalogInput(_heater, 1);
        }

        public override void ConfigureRTD()
        {
            RTD_101.Gain = Settings.GainRTD[0];
            RTD_103.Gain = Settings.GainRTD[1];
            RTD_101.Offset = Settings.OffsetRTD[0];
            RTD_103.Offset = Settings.OffsetRTD[1];
        }
    }
}
