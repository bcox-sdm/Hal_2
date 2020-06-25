using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T3HelixMotion : IConverter
    {
        private List<AxisArcMove> _Moves;
        private int _Speed;
        private int _EndSpeed;
        private int _AditionalCycles;
        private ArcDirection _Direction;
        public T3HelixMotion(List<AxisArcMove> moves, ArcDirection direction, int speed, int endSpeed)
        {
            _Moves = moves;
            _Speed = speed;
            _EndSpeed = endSpeed;
            _AditionalCycles = 0;
            _Direction = direction;
        }

        public T3HelixMotion(List<AxisArcMove> moves, ArcDirection direction, int speed, int endSpeed, int aditionalCycles)
        {
            _Moves = moves;
            _Speed = speed;
            _EndSpeed = endSpeed;
            _AditionalCycles = aditionalCycles;
            _Direction = direction;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T3_HelixMotion(_Moves.Select(x => x.Port).ToList(), _Moves.Select(x => x.TargetPosition).ToArray(), _Moves.Select(x => x.Center).ToArray(), _Direction, _Speed, _EndSpeed, _AditionalCycles);
        }
    }
}
