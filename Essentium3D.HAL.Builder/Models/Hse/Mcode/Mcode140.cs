using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets Bed Temp
    /// </summary>
    public class Mcode140 : McodeRequestSet
    {
        public Mcode140()
        {
            var registers = new RegistersCommon101();
            var gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(registers.MCODE_REQUEST_BED);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(registers.MCODE_SETPOINT_BED));
        }
    }
}
