using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes
{
    /// <summary>
    /// Wait
    /// </summary>
    class Gcode4 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            int msTime = 0;
            if (node.Arguments.ContainsKey('S') && node.Arguments['S'] != null) //Check Seconds Command
            {
                msTime = (int)node.Arguments['S'] * AuxiliaryConstants.SEC_TO_MS;

            }
            else
            {
                if (node.Arguments.ContainsKey('P') && node.Arguments['P'] != null) // Check miliseconds command
                {
                    msTime = (int)node.Arguments['P'];
                }
            }
            if (msTime > 0)
                result.Add(CNCSegmentTypes.Get_T4_DelaySegment(msTime));
            return result;
        }
    }
}
