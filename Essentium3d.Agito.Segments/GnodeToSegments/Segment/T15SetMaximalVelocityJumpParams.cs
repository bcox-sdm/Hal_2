using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T15SetMaximalVelocityJumpParams : IConverter
    {
        private List<AxisMove> _Moves;
        private int _Speed;
        private int _EndSpeed;
        private VelocityJumpMode _velocityJumpMode;
        public T15SetMaximalVelocityJumpParams(List<AxisMove> moves, VelocityJumpMode velocityJumpMode)
        {
            _Moves = moves;
            _velocityJumpMode = velocityJumpMode;
        }

        public T15SetMaximalVelocityJumpParams(List<AxisMove> moves)
        {
            _Moves = moves;
            _velocityJumpMode = VelocityJumpMode.ApplyJumpMode;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T15_SetMaximalVelocityJumpParameters(_Moves.Select(x => x.Port).ToList(), _Moves.Select(x => x.TargetPosition).ToArray(), _velocityJumpMode);
        }
    }
}
