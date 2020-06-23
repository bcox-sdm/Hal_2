using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T14AutomaticCornerMotion : IConverter
    {
        private List<PortId> _InvolvedAxes;
        private CNCSegment _PreviousSegment;
        public T14AutomaticCornerMotion(List<PortId> involvedAxes, CNCSegment previousSegment)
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
