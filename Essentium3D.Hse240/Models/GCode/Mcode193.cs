
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse240.Models;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets Build volume heater temp in back
    /// </summary>
    public class Mcode193 : Mcode
    {
        readonly Registers registers = new Registers();

        protected override bool Blocking { get; set; } = true;

        public Mcode193()
        {
            RequestRegister = new Register(registers.Controller101.MCODE_REQUEST_BV_HEATER3);
            SetpointRegister = new Register(registers.Controller101.MCODE_REQUEST_BV_HEATER3);
        }
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            List<CNCSegment> result;
            RequestSetParameterList.Clear();  // Clear elements otherwise you will stack your new commands on the ones from the last call to the mcode. 

            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List. 
            var registers = new Registers();
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            requestSetParameters.CodeChar = 'S';
            requestSetParameters.RequestRegister = new Register(registers.Controller101.MCODE_REQUEST_BV_HEATER3);
            requestSetParameters.RequestValue = 1;
            requestSetParameters.SetpointRegister = new Register(registers.Controller101.MCODE_SETPOINT_BV_HEATER3);
            requestSetParameters.SetpointValue = (int)node.Arguments[requestSetParameters.CodeChar].Value;

            RequestSetParameterList.Add(requestSetParameters);
            #endregion

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);

        }
    }
}
