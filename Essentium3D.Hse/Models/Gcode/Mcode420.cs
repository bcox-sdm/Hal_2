
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Swaps between Error maps. 
    /// L argument represents the head of the error map we swap to.
    /// </summary>
    public class Mcode420 : Mcode
    {
        protected override bool Blocking { get; set; } = true;

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            List<CNCSegment> result;
            RequestSetParameterList.Clear();  // Clear elements otherwise you will stack your new commands on the ones from the last call to the mcode. 

            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List. 
            var registers = new RegistersCommon101();
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            requestSetParameters.CodeChar = 'L';
            requestSetParameters.RequestRegister = new Register(registers.ERR_MAP_SWAP_ACTIVE);
            requestSetParameters.RequestValue = 1;
            requestSetParameters.SetpointRegister = new Register(registers.ERRMAP_TOOLHEAD);
            requestSetParameters.SetpointValue = (int)node.Arguments[requestSetParameters.CodeChar].Value;

            RequestSetParameterList.Add(requestSetParameters);
            #endregion

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);
        }
    }
}
