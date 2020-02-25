using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments.GnodeToSegments.Segment
{
    public class T14AutomaticCornerMotion : IConverter
    {
        private List<CNCAxisId> _InvolvedAxes;
        private CNCSegment _PreviousSegment;
        public T14AutomaticCornerMotion(List<CNCAxisId> involvedAxes, CNCSegment previousSegment)
        {
            _InvolvedAxes = involvedAxes;
            _PreviousSegment = previousSegment;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T14_AutomaticCorner(_InvolvedAxes,_PreviousSegment);
        }
    }
}
