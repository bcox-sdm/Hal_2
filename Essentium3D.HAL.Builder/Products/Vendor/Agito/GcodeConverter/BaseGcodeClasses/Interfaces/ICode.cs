using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Interfaces
{
    public interface ICode
    {
        List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, ConversionState conversionState);
    }
}
