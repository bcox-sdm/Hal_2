using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{
    /// <summary>
    /// Sets Flash Fuse power.
    /// </summary>
    public class MCode255 : Mcode
    {
        protected override bool Blocking { get; set; } = false;

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            List<CNCSegment> result;

            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List. 
            var registers101 = new Registers();
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            requestSetParameters.CodeChar = 'S';
            requestSetParameters.RequestRegister = new Register(registers101.Controller101.MCODE_REQUEST_FF);
            requestSetParameters.RequestValue = 1;
            requestSetParameters.SetpointRegister = new Register(registers101.Controller101.MCODE_SETPOINT_FF);
            requestSetParameters.SetpointValue = (int)node.Arguments[requestSetParameters.CodeChar].Value;

            requestSetParameters.CodeChar = 'P';
            requestSetParameters.RequestRegister = new Register(registers101.Controller101.MCODE_REQUEST_FF);
            requestSetParameters.RequestValue = 1;
            requestSetParameters.SetpointRegister = new Register(registers101.Controller101.MCODE_SETPOINT_POT_FF);
            requestSetParameters.SetpointValue = (int)node.Arguments[requestSetParameters.CodeChar].Value;

            RequestSetParameterList.Add(requestSetParameters);
            #endregion

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);

        }
    }
}
