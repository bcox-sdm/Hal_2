using Essentium3D.Agito.Core.Segments;
using Essentium3D.Hse.Models;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces
{
    public interface ICodeHse
    {
        List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState);
    }
}
