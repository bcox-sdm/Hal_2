using Essentium3D.Agito.Core.Segments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Segments.Factory
{
    interface IConverter
    {
        CNCSegment GetSegment();
    }
}
