using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models.Gcode
{
    public abstract class GcodeBase : ICode
    {
        protected abstract List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, IConversionState conversionState)
        {
            return _convert(node, conversionState);
        }
    }
}
