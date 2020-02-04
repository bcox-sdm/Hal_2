using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3d.Agito.Segments.GnodeToSegments.Segment
{
    public class T17MultipleWriteToUserArray : IConverter
    {
        private ArrayType _ArrayType;
        private int _Index;
        private int[] _Value;
        private CNCAxisId _CncAxisId;

        public T17MultipleWriteToUserArray(ArrayType arrayType, int index, int[] value)
        {
            _ArrayType = arrayType;
            _Index = index;
            _Value = value;
            _CncAxisId = CNCAxisId.A;
        }

        public T17MultipleWriteToUserArray(ArrayType arrayType, int index, int[] value, CNCAxisId cncAxisId = CNCAxisId.A)
        {
            _ArrayType = arrayType;
            _Index = index;
            _Value = value;
            _CncAxisId = cncAxisId;
        }
        public CNCSegment GetSegment()
        {
            return CNCSegmentTypes.Get_T17_MultipleWriteToArray(_ArrayType,_Index,_Value,_CncAxisId);
        }
    }
}
