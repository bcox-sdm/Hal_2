using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets IR1 temp and waits until it reaches temp
    /// </summary>
    public class Mcode191 : Mcode
    {
        readonly RegistersCommon101 registers = new RegistersCommon101();
        override protected bool HeadSpecificMcode { get; set; } = false; // Used in the base Mcode class

        public Mcode191()
        {
            // Instantiate this Mcode's RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head (if head specific). 
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            // S argument's request set registers
            requestSetParameters.CodeChar = 'S';
            requestSetParameters.Blocking = true;
            requestSetParameters.RequestRegister = new Register(registers.BLOCKING_MCODE_REQUEST_BV_HEATER1);  // For 240 this is the register for all build volume heaters, due to 240 BV heater control type.
            requestSetParameters.SetpointRegister = new Register(registers.BLOCKING_MCODE_SETPOINT_BV_HEATER1);

            RequestSetParameterList.Add(requestSetParameters);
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
            List<CNCSegment> result;

            // Update the request and setpoint values as read in from the Gcode.
            ArgumentsRequestSetParams('S').RequestValue = 1;
            ArgumentsRequestSetParams('S').SetpointValue = (int)node.Arguments['S'].Value;

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);
        }
    }
}
