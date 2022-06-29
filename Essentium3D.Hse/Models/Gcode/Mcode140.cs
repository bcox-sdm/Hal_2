
using Essentium3D.Hse.Interfaces;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using Essentium3D.Agito.Core.Segments;
using System;
using Essentium3D.Hse.Enumerations;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets Bed Temp
    /// </summary>
    public class Mcode140 : Mcode
    {
        readonly RegistersCommon101 registers = new RegistersCommon101();

        protected override bool Blocking { get; set; } = false;

        public Mcode140()
        {
            // Instantiate this Mcode's RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head (if head specific). 
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            // S argument's request set registers
            requestSetParameters.CodeChar = 'S';
            requestSetParameters.RequestRegister = new Register(registers.MCODE_REQUEST_BED);
            requestSetParameters.SetpointRegister = new Register(registers.MCODE_SETPOINT_BED);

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
            RequestSetParameterList.Clear();  // Clear elements otherwise you will stack your new commands on the ones from the last call to the mcode. 

            // Update the request and setpoint values as read in from the Gcode.
            ArgumentsRequestSetParams('S').RequestValue = 1;
            ArgumentsRequestSetParams('S').SetpointValue = (int)node.Arguments['S'].Value;

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);
        }       
    }
}
