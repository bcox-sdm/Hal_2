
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
        protected override bool Blocking { get; set; } = false;
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            List<CNCSegment> result;

            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List. 
            var registers = new RegistersCommon101();
            RequestSetParameters requestSetParameters = new RequestSetParameters();

            requestSetParameters.CodeChar = 'S';
            requestSetParameters.RequestRegister = new Register(registers.MCODE_REQUEST_BED);
            requestSetParameters.RequestValue = 1;
            requestSetParameters.SetpointRegister = new Register(registers.MCODE_SETPOINT_BED);
            requestSetParameters.SetpointValue = (int)node.Arguments[requestSetParameters.CodeChar].Value;

            RequestSetParameterList.Add(requestSetParameters);
            #endregion

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);

        }       
    }
}
