using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments.GnodeToSegments.Segment
{
    public class T8WriteDOutPort : IConverter
    {
        private CNCAxisId _CncAxisId;
        private int _DO_Port;
        private int _EndSpeed;
        public T8WriteDOutPort(CNCAxisId cncAxisId, int DO_Port)
        {
            _CncAxisId= cncAxisId;
            _DO_Port = DO_Port;
            
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T8_WriteDiscreteOutput(_CncAxisId, _DO_Port);
        }
    }
}
