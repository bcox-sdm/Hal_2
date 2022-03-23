using Essentium3D.HAL.Builder.Data;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Sets IR1 Temp
    /// </summary>
    public class Mcode141 : McodeRequestSet
    {
        public Mcode141()
        {
            var registers = new RegistersCommon101();
            var gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(registers.MCODE_REQUEST_IR1);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(registers.MCODE_SETPOINT_IR1));
        }
    }
}
