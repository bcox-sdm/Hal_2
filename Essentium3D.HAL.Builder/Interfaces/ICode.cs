using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface ICode
    {
        List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState);
    }
}
