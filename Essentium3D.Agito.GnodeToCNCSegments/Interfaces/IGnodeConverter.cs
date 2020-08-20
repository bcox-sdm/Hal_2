using Essentium3D.Agito.Segments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.GnodeToCNCSegments.Interfaces
{
    public interface IGnodeConverter
    {
        List<CNCSegment> Parse();
    }
}
