using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces.Cnc
{
    public interface ICode
    {
        List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState);
    }
}
