using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Finish Moves
    /// </summary>
    public class Mcode400 : Mcode
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        public Mcode400(List<AgitoToolheadBase> toolHeads)
        {
            // Instantiate this Mcodes RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head. 
            foreach (AgitoToolheadBase toolHead in toolHeads)
            {
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.Blocking = true;
                requestSetParameters.ToolheadId = (int)toolHead.ID;
                requestSetParameters.RequestRegister = eAxis.CncMotionMode;

                RequestSetParameterList.Add(requestSetParameters);
            }
        }

        /// <summary>
        /// Updates the request and setpoint values as read in from the Gcode.
        /// Segments will be generated in the base._convert() method using data stored in RequestSetpoint List.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <param name="conversionState"></param>
        /// <returns></returns>
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            
            List<CNCSegment> result = new List<CNCSegment>();
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);

            // Buffer Motions
            foreach (var toolHeadId in involvedToolHeads)
            {
                // Only set the Request register and value because this is a pure blocking mcode with no setpoint arguments.
                ArgumentsRequestSetParams('S', toolHeadId).RequestValue = 1;
            }

            // Do NOT call base._convert() here because we only want to generate the wating segment (not the request/set segments),
            // which will happen when the Convert() method is called from the mcode class. 
            return result;
        }
    }
}