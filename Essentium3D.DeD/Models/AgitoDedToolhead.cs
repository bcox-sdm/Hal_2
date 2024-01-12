using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.DeD.Interfaces;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.DeD.Models
{
    public class AgitoDedToolhead : ToolheadBase
    {
        public new IToolheadDeDSettings Settings { get; protected set; }
        public IDigitalInput TouchSensor { get; }
        public Register Reg_MoveToTouch { get; set; }
        public Register Reg_MaxMoveToTouch { get; set; }
        public Register Reg_TouchSpeed { get; set; }
        public IDigitalInput WireInContact { get; set; }
        public IDigitalInput EStopPressed { get; set; }

        public AgitoDedToolhead(List<Axis> axes, AgitoExtruder extruder, IToolheadDeDSettings toolHeadConfig) : base(axes, extruder, toolHeadConfig)
        {
            Settings = toolHeadConfig;
            PortId portID = toolHeadConfig.WireContactInputPort.ParseEnum<PortId>();
            IOModule IOSource = new IOModule(portID, axes[0].Messenger);
                                                                    // Note that this assumes that the wire contact port will be on the same messenger as axis 0.  True for DED.
            WireInContact = new AgitoDigitalInput(IOSource, toolHeadConfig.WireContactInputNum);
            TouchSensor = new AgitoDigitalInput(axes.First(axis => axis.PortIdChar == toolHeadConfig.TouchSensorPort), toolHeadConfig.TouchSensorInputNum);

            portID = toolHeadConfig.EStopPressedInputPort.ParseEnum<PortId>();
            IOSource = new IOModule(portID, axes[0].Messenger);     // Note that this assumes that the wire contact port will be on the same messenger as axis 0.  True for DED.
            EStopPressed = new AgitoDigitalInput(IOSource, toolHeadConfig.EStopPressedInputNum);
        }

    }
}
