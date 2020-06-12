using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments.GnodeToSegments.Segment
{
    public class T7SetInitialPositions : IConverter
    {
        private List<AxisMove> _Moves;
        
        public T7SetInitialPositions(List<AxisMove> moves)
        {
            _Moves = moves;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T7_SetInitialPositions(_Moves.Select(x => x.Port).ToList(), _Moves.Select(x => x.TargetPosition).ToArray());
        }
    }
}
