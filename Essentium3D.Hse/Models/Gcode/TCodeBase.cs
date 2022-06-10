using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public abstract class TCodeBase : ICode
    {
        abstract protected List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            return _convert(node, toolHeads, conversionState);
        }
    }
}
