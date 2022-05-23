using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;

using System.Collections.Generic;
using System.Diagnostics;

namespace Essentium3D.HAL.Builder.Models
{
    public abstract class McodeBlocking : ICodeHse
    {
        protected int blockingRegister = -999;
        protected TriggerType blockingTrigger = TriggerType.EqualTo;
        protected int blockingValue = 0;
        protected abstract List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState);

        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            var segments = _convert(node, toolHeads, conversionState);

            Debug.Assert(blockingRegister != -999, "blockingRegister not assigned in implementation");

            /// Makes an Mcode a waiting Mcode.
            /// Sets the wait register at start of Mcode and adds to the end a segment for wait until that register is cleared.
            CNCSegment setCncWaitSegment;
            CNCSegment startCncWaitSegment;

            setCncWaitSegment = new T9WriteToArray(ArrayType.GenData, blockingRegister, 1).GetSegment();
            segments.Insert(0, setCncWaitSegment);

            startCncWaitSegment = CNCSegmentTypes.Get_T12_WaitUsingArray(ArrayType.GenData, blockingRegister, blockingTrigger, blockingValue);
            segments.Add(startCncWaitSegment);

            return segments;
        }
    }
}
