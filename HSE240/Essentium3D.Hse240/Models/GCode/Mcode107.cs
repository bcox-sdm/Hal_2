using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse240.Models;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Turn off the part fans.
    /// (Must be machine specific Mcode because the registers are different.) 
    /// </summary>
    public class Mcode107 : Mcode
    {
        readonly Registers registers = new Registers();
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        public Mcode107(List<AgitoToolheadBase> toolHeads)
        {
            // Instantiate this Mcodes RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head. 
            foreach (AgitoToolheadBase toolHead in toolHeads)
            {

                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = (int)toolHead.ID;

                switch (toolHead.ID)
                {
                    case ToolHeadId.T0:
                        requestSetParameters.RequestRegister = new Register(registers.Controller101.PART_FAN_T0_M107_REQUEST);
                        requestSetParameters.SetpointRegister = new Register(registers.Controller101.PART_FAN_T0_M107_SETPOINT);

                        break;
                    case ToolHeadId.T1:

                        requestSetParameters.RequestRegister = new Register(registers.Controller101.PART_FAN_T1_M107_REQUEST); 
                        requestSetParameters.SetpointRegister = new Register(registers.Controller101.PART_FAN_T1_M107_SETPOINT); 
                        break;
                    case ToolHeadId.NoHead:
                        break;
                    default:
                        break;
                }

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
            
            List<CNCSegment> result;
            var involvedToolHeads = ConversionUtilities.GetInvolvedToolHeads(node, cs);

            if (node.Arguments.ContainsKey('P'))
            {
                involvedToolHeads.Clear();
                involvedToolHeads.Add((int)node.Arguments['P']);
            }


            // Buffer Motions
            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                // Update request setpoint for S argument, per head, with new request and setpoint values. 
                ArgumentsRequestSetParams('S', toolHeadId).RequestValue = 1;

            }

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, toolHeads, conversionState);


            return result;
        }
    }
}