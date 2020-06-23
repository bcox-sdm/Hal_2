using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T10RelativeAbsolute : IConverter
    {
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T10_RelativeAbsolute();
        }
    }
}
