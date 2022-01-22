using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes
{
    abstract public class Gcode : ICode
    {
        abstract protected List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, ConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            return _convert(node, toolHeads, conversionState);
        }
    }
}
