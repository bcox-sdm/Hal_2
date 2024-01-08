using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{
    class TCode1 : TCodeBase
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
             
            var registers = new Registers();

            int activeHead = node.Code;
            var activeHeadReg = new Register(registers.Controller101.ACTIVE_TOOL_HEAD);

            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(activeHeadReg.ArrayType, activeHeadReg.Index, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());
            return result;
        }
    }
}
