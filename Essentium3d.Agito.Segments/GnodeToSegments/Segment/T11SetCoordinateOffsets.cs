using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T11SetCoordinateOffsets : IConverter
    {
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T11_SetCoordinatesOffsets();
        }
    }
}
