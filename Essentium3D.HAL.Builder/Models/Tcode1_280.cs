using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    class Tcode1_280 : Tcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            var gcu = new GCodeUtilities();

            int activeHead = node.Code;
            int activeHeadReg = gcu.GetRegisterIntFromString(Controller101_Registers280_DEPRICATED.ACTIVE_TOOL_HEAD);
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(ArrayType.GenData, activeHeadReg, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());
            return result;
        }
    }
}
