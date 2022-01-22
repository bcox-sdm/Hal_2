using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes
{
    /// <summary>
    /// **Mcode MUST use S argument for value of Set parameter. **
    /// 
    /// Basic Mcode class that will write to two GenData registers. 
    /// Meant to be inheated and have RequestReg and SetReg, written from class that inherited this one. 
    /// </summary>
    public class McodeRequestSet : Mcode
    {
        public int RequestReg { get; protected set; }
        public Dictionary<char, int> SetPointReg { get; protected set; } = new Dictionary<char, int>(); // JJF -- TAG-MCODE_TEST value null error

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray setPointSeg;

            // Create single segment to write to request register
            T9WriteToArray requestSeg = new T9WriteToArray(ArrayType.GenData, RequestReg, 1);
            result.Add(requestSeg.GetSegment());

            // Create as many segments as there are predefined arguments to the Mcode. Write to each setpoint register. 
            foreach (KeyValuePair<char, int> setPoint in SetPointReg)
            {
                if (node.Arguments.ContainsKey(setPoint.Key))
                {
                    setPointSeg = new T9WriteToArray(ArrayType.GenData, setPoint.Value, (int)node.Arguments[setPoint.Key]);
                    result.Add(setPointSeg.GetSegment());
                }
            }

            return result;
        }
    }
}
