using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Interfaces;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    public abstract class TcodeBase : ICodeHse
    {
        abstract protected List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            return _convert(node, toolHeads, conversionState);
        }
    }
}
