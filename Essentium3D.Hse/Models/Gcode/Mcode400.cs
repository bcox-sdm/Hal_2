using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Finish Moves
    /// </summary>
    public class Mcode400 : Mcode
    {
        protected override bool Blocking { get; set; } = true;

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            List<CNCSegment> result = new List<CNCSegment>();
            GCodeUtilities gcu = new GCodeUtilities();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);
            RequestSetParameterList.Clear();  // Clear elements otherwise you will stack your new commands on the ones from the last call to the mcode. 

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                RequestSetParameters requestSetParameters = new RequestSetParameters();
                
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;

                // Only set the Request register and value because this is a pure blocking mcode with no setpoint arguments.
                requestSetParameters.RequestRegister = eAxis.CncMotionMode;
                requestSetParameters.RequestValue = (int)ExtruderMotionModeType.STANDBY;
            }

            // Do NOT call base._convert() here because we only want to generate the wating segment (not the request/set segments),
            // which will happen when the Convert() method is called from the mcode class. 
            return result;
        }
    }
}