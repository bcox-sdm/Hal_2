using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T4Delay : IConverter
    {
        private int _Delay;
        public T4Delay( int delay)
        {
            _Delay = delay;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T4_DelaySegment(_Delay);
        }
    }
}
