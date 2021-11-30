using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Segments;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Interfaces
{
    public interface ICode
    {
        List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState);
    }
}
