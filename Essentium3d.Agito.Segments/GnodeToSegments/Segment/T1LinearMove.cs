
using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments.GnodeToSegments.Segment
{
    public class T1LinearMove : IConverter
    {
        private List<AxisMove> _Moves;
        private int _Speed;
        private int _EndSpeed;
        public T1LinearMove(List<AxisMove> moves, int speed, int endSpeed) {
            _Moves = moves;
            _Speed = speed;
            _EndSpeed = endSpeed;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T1_LinearMotion(_Moves.Select(x => x.Axis).ToList(), _Moves.Select(x => x.TargetPosition).ToArray(),_Speed,_EndSpeed);
        }
    }
}
