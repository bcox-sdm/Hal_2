using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments.GnodeToSegments.Segment
{
    public class T12WaitUsingUserArray : IConverter
    {
        private ArrayType _ArrayType;
        private int _Index;
        private TriggerType _TriggerType;
        private int _TriggerValue;
        private CNCAxisId _CncAxisId;
        public T12WaitUsingUserArray(ArrayType arrayType, int index, TriggerType triggerType, int triggerValue)
        {
            _ArrayType = arrayType;
            _Index = index;
            _TriggerType = triggerType;
            _TriggerValue = triggerValue;
            _CncAxisId = CNCAxisId.A;

        }

        public T12WaitUsingUserArray(ArrayType arrayType, int index, TriggerType triggerType, int triggerValue, CNCAxisId cncAxisId)
        {
            _ArrayType = arrayType;
            _Index = index;
            _TriggerType = triggerType;
            _TriggerValue = triggerValue;
            _CncAxisId = cncAxisId;
        }

        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T12_WaitUsingArray(_ArrayType, _Index, _TriggerType, _TriggerValue, _CncAxisId);
        }
    }
}
