using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// **Mcode MUST use S argument for value of Set parameter. **
    /// 
    /// Basic Mcode class that will write to two GenData registers and setup blocking registers. 
    /// Meant to be inheated and have RequestReg and SetReg, written from class that inherited this one. 
    /// </summary>
    public class McodeRequestSetBlocking : McodeBlocking
    {
        public int RequestReg { get; protected set; }
        public int SetReg { get; protected set; }

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            T9WriteToArray setSeg = new T9WriteToArray(ArrayType.GenData, SetReg, (int)node.Arguments['S']);
            T9WriteToArray requestSeg = new T9WriteToArray(ArrayType.GenData, RequestReg, 1);
            result.Add(setSeg.GetSegment());
            result.Add(requestSeg.GetSegment());
            return result;
        }
    }
}
