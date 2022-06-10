using Essentium3D.Hse.Models;

namespace Essentium3D.Hse280.Models
{
    /// <summary>
    /// Sets Flash Fuse power.
    /// </summary>
    public class MCode255 : McodeRequestSet
    {
        public MCode255()
        {
            var registers = new Registers();
            var gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(registers.Controller101.MCODE_REQUEST_FF);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(registers.Controller101.MCODE_SETPOINT_FF));
            SetPointReg.Add('P', gcu.GetRegisterIntFromString(registers.Controller101.MCODE_SETPOINT_POT_FF));
        }
    }
}
