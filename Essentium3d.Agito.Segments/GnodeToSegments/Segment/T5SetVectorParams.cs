using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Segments.GnodeToSegments.Segment
{
    public class T5SetVectorParams : IConverter
    {
        private int _SpeedPercentInternal;
        private int _VectorAccel;
        private int _VectorDecel;
        private int _VectorJerk;
        public T5SetVectorParams(int speedPercentInternal, int vectorAccel, int vectorDecel, int vectorJerk)
        {
            _SpeedPercentInternal = speedPercentInternal;
            _VectorAccel = vectorAccel;
            _VectorDecel = vectorDecel;
            _VectorJerk = vectorJerk;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T5_SetVectorParameter(_SpeedPercentInternal, _VectorAccel, _VectorDecel, (JerkType)_VectorJerk);
        }
    }
}
