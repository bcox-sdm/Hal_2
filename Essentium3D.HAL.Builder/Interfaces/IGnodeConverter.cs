using Essentium.Converter;
using Essentium3d.Agito.Segments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IGnodeConverter
    {
        List<CNCSegment> Parse();
    }
}
