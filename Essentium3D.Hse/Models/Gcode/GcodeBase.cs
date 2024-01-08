using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models.Gcode
{
    public abstract class GcodeBase : ICode
    {
        protected abstract List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            return _convert(node, toolHeads, conversionState);
        }
    }
}
