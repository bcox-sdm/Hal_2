using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class AgitoToolhead240 : AgitoToolheadBase, IToolHeadHSE
    {
        public AgitoToolhead240(List<AgitoMainAxis> mainAxes, AgitoExtruder extruder, AgitoHeater heater, ToolHeadParametersType toolHeadConfig) : base(mainAxes, extruder, heater, toolHeadConfig)
        {

        }
    }
}
