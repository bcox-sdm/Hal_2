using Essentium3D.HAL.Builder.Data;

namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Sets bed temp and waits until it reaches temp
    /// </summary>
    public class Mcode190 : McodeRequestSetBlocking
    {
        public Mcode190()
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
