
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Swaps between Error maps. 
    /// L argument represents the head of the error map we swap to.
    /// </summary>
    public class Mcode420 : Mcode
    {
        readonly RegistersCommon101 registers = new RegistersCommon101();
        override protected bool HeadSpecificMcode { get; set; } = false; // Set false for M420 because the L code specifies the head it wants to act on, not based on the active head. 

        public Mcode420()
        {
            // Instantiate this Mcode's RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head (if head specific). 
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            // L argument's request set registers
            requestSetParameters.CodeChar = 'L';
            requestSetParameters.Blocking = true;
            requestSetParameters.RequestRegister = new Register(registers.ERR_MAP_SWAP_ACTIVE);
            requestSetParameters.SetpointRegister = new Register(registers.ERRMAP_TOOLHEAD);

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
            ArgumentsRequestSetParams('L').RequestValue = 1;
            ArgumentsRequestSetParams('L').SetpointValue = (int)node.Arguments['L'].Value;

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);
        }
    }
}
