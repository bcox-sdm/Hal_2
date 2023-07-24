using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Interfaces;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Support.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.DeD.Models
{
    public class AgitoDedToolhead : AgitoToolheadBase
    {
        public new IToolheadDeDSettings Settings { get; protected set; }
        public Register Reg_MoveToTouch { get; set; }
        public Register Reg_MaxMoveToTouch { get; set; }
        public IDigitalInput WireContactInput { get; set; }

        public AgitoDedToolhead(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, IToolheadSettings toolHeadConfig) : base(axes, extruder, heater, toolHeadConfig)
        {
            Settings = base.Settings as IToolheadDeDSettings;

            WireContactInput = new AgitoDigitalInput(axes.First(axis => axis.PortIdChar == Settings.WireContactInputPort), Settings.WireContactInputNum);
        }

        public override void ConfigureRTD()
        {
            RTD_101.Gain = Settings.GainRTD[0];
            RTD_101.Offset = Settings.OffsetRTD[0];
        }
    }
}
