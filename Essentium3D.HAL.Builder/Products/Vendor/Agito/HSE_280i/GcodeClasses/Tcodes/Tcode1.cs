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

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Tcodes
{
    class Tcode1 : Tcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            GCodeUtilities gcu = new GCodeUtilities();

            int activeHead = node.Code;
            int activeHeadReg = gcu.GetRegisterIntFromString(Controller101_Registers.ACTIVE_TOOL_HEAD);
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(ArrayType.GenData, activeHeadReg, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());
            return result;
        }
    }
}
