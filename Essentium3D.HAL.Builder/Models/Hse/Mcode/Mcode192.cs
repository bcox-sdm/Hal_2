using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets IR2 temp and waits until it reaches temp
    /// </summary>
    public class Mcode192 : McodeRequestSetBlocking
    {
        public Mcode192()
        {
            var registers = new RegistersCommon101();
            var gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(registers.MCODE_REQUEST_IR2);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(registers.MCODE_SETPOINT_IR2));
        }

    }
}
