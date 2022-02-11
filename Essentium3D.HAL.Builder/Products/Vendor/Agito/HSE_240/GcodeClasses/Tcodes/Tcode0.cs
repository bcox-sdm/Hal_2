using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Tcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.GcodeClasses.Tcodes
{
    class Tcode0 : Tcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            throw new System.NotImplementedException();
        }
    }
}
