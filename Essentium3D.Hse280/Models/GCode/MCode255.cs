using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{
    /// <summary>
    /// Sets Flash Fuse power.
    /// </summary>
    public class MCode255 : Mcode
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            List<CNCSegment> result;

            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List. 
            var registers101 = new Registers();
            RequestSetParameters requestSetParametersS = new RequestSetParameters();

            requestSetParametersS.CodeChar = 'S';
            requestSetParametersS.RequestRegister = new Register(registers101.Controller101.MCODE_REQUEST_FF);
            requestSetParametersS.RequestValue = 1;
            requestSetParametersS.SetpointRegister = new Register(registers101.Controller101.MCODE_SETPOINT_FF);
            requestSetParametersS.SetpointValue = (int)node.Arguments[requestSetParametersS.CodeChar].Value;
            RequestSetParameterList.Add(requestSetParametersS);

            RequestSetParameters requestSetParametersP = new RequestSetParameters();
            requestSetParametersP.CodeChar = 'P';
            requestSetParametersP.RequestRegister = new Register(registers101.Controller101.MCODE_REQUEST_FF);
            requestSetParametersP.RequestValue = 1;
            requestSetParametersP.SetpointRegister = new Register(registers101.Controller101.MCODE_SETPOINT_POT_FF);
            requestSetParametersP.SetpointValue = (int)node.Arguments[requestSetParametersP.CodeChar].Value;
            RequestSetParameterList.Add(requestSetParametersP);
            #endregion

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);

        }
    }
}
