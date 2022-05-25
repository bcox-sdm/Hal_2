using Essentium3D.HAL.Builder.Data;
using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets IR1 temp and waits until it reaches temp
    /// </summary>
    public class Mcode191 : McodeRequestSetBlocking
    {
        public Mcode191()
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
