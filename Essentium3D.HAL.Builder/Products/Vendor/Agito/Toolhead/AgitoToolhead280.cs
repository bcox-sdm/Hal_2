using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.IOs;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class AgitoToolhead280 : AgitoToolheadBase, IToolHeadHSE
    {
        private IAnalogInput RTD_103 { get; set; }
        public IDigitalInput TouchSensor { get; }

        public AgitoToolhead280(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, ToolHeadParametersType toolHeadConfig) : base(mainAxes, extruder, heater, toolHeadConfig)
        {
            TouchSensor = new DigitalInput(mainAxes.First(axis => axis.PortIdChar == toolHeadConfig.TouchSensorPort), toolHeadConfig.TouchSensorInputNum);
            RTD_103 = new AnalogInput(_heater, 1);
        }

        public AgitoToolhead280(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelayClose, IDigitalOutput hSafetyRelayOpen) : base(mainAxes, extruder, heater, id, partFan, touchSensor, hSafetyStatus, hSafetyRelayClose, hSafetyRelayOpen)
        {
            TouchSensor = touchSensor;
        }

        /// <summary>
        /// Downloads RTD parameters to controller
        /// </summary>
        internal override void ConfigureRTD()
        {
            RTD_103.Gain = Configuration.GainRTD[1];
            RTD_103.Offset = Configuration.OffsetRTD[1];
         
            base.ConfigureRTD();
        }
    }
}
