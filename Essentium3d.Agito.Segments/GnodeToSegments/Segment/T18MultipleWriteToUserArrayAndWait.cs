using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments.GnodeToSegments.Segment
{
    public class T18MultipleWriteToUserArrayAndWait : IConverter
    {
        private ArrayType _ArrayType;
        private int _Index;
        private TriggerType _TriggerType;
        private int _TriggerIndex;
        private int _TriggerValue;
        private int[] _Values;
        private CNCAxisId _CncAxisId;
        public T18MultipleWriteToUserArrayAndWait(ArrayType arrayType, int index, int[] values, int triggerIndex, TriggerType triggerType, int triggervalue)
        {
            _ArrayType = arrayType;
            _Index = index;
            _TriggerType = triggerType;
            _TriggerIndex = triggerIndex;
            _Values = values;
            _TriggerIndex = triggerIndex;
            _TriggerValue = triggervalue;
            _CncAxisId = CNCAxisId.A;

        }

        public T18MultipleWriteToUserArrayAndWait(ArrayType arrayType, int index, int[] values, int triggerIndex, TriggerType triggerType, int triggervalue, CNCAxisId cncAxisId)
        {
            _ArrayType = arrayType;
            _Index = index;
            _TriggerType = triggerType;
            _TriggerIndex = triggerIndex;
            _Values = values;
            _TriggerIndex = triggerIndex;
            _TriggerValue = triggervalue;
            _CncAxisId = cncAxisId;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T18_MultipleWriteToArrayAndWait(_ArrayType, _Index,_Values,_TriggerIndex, _TriggerType, _TriggerValue, _CncAxisId);
        }
    }
}
