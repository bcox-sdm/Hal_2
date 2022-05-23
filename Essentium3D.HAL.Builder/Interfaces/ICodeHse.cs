using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Models;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ICodeHse
    {
        List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState);
    }
}
