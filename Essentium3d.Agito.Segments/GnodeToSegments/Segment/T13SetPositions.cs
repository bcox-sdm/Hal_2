using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T13SetPositions : IConverter
    {
        private List<AxisMove> _Moves;
       
        public T13SetPositions(List<AxisMove> moves)
        {
            _Moves = moves;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T13_SetPositions(_Moves.Select(x => x.Port).ToList(), _Moves.Select(x => x.TargetPosition).ToArray());
        }
    }
}
