using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets IR2 temp and waits until it reaches temp
    /// </summary>
    public class Mcode192 : Mcode
    {
        readonly RegistersCommon101 registers = new RegistersCommon101();

        protected override bool Blocking { get; set; } = true;

        public Mcode192()
        {
            RequestRegister = new Register(registers.MCODE_REQUEST_BV_HEATER2);
            SetpointRegister = new Register(registers.MCODE_REQUEST_BV_HEATER2);
        }
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            List<CNCSegment> result;
            RequestSetParameterList.Clear();  // Clear elements otherwise you will stack your new commands on the ones from the last call to the mcode. 

            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List. 
            var registers = new RegistersCommon101();
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            requestSetParameters.CodeChar = 'S';
            requestSetParameters.RequestRegister = new Register(registers.MCODE_REQUEST_BV_HEATER2);
            requestSetParameters.RequestValue = 1;
            requestSetParameters.SetpointRegister = new Register(registers.MCODE_REQUEST_BV_HEATER2);
            requestSetParameters.SetpointValue = (int)node.Arguments[requestSetParameters.CodeChar].Value;

            RequestSetParameterList.Add(requestSetParameters);
            #endregion

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);
        }
    }
}
