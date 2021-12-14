using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking
{
    public abstract class McodeBlocking : ICode
    {
        protected int blockingRegister = -999;

        protected abstract List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState);
        public List<CNCSegment> Convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            var segments = _convert(node, toolHeads, conversionState);

            /// Makes an Mcode a waiting Mcode.
            /// Sets the wait register at start of Mcode and adds to the end a segment for wait until that register is cleared.
            CNCSegment setCncWaitSegment;
            CNCSegment startCncWaitSegment;

            setCncWaitSegment = new T9WriteToArray(ArrayType.GenData, blockingRegister, 1).GetSegment();
            segments.Insert(0, setCncWaitSegment);

            startCncWaitSegment = CNCSegmentTypes.Get_T12_WaitUsingArray(ArrayType.GenData, blockingRegister, TriggerType.EqualTo, 0);
            segments.Add(startCncWaitSegment);

            return segments;
        }
    }
}
