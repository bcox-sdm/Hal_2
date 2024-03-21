using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Wait
    /// </summary>
    public class Gcode4 : GcodeBase
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState)
        {
            var toolHeads = conversionState.ToolHeads;
            List<CNCSegment> result = new List<CNCSegment>();

            if (DryRunMode)
                return result;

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
