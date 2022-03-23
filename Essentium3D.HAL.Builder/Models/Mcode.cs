using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.HAL.Builder.Models
{
    public abstract class Mcode : ICode
    {
        abstract protected List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            return _convert(node, toolHeads, conversionState);
        }
    }
}
