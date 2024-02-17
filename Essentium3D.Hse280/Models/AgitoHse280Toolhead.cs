using Essentium3D.Agito.Core;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse280.Interfaces;
using Essentium3D.Support.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{
    public class AgitoHse280Toolhead : HseToolheadBase
    {
        public new IToolHeadSettings280 Settings { get; protected set; }
        internal IAnalogInput RTD_103 { get; private set; }
        public double MappingXStart { get; set; }

        public AgitoHse280Toolhead(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IToolHeadSettings280 toolHeadConfig) : base(axes, extruder, heater, toolHeadConfig)
        {
            Settings = toolHeadConfig;
            RTD_103 = new AgitoAnalogInput(_heater, 1);
            MappingXStart = Settings.MappingXStart;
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
