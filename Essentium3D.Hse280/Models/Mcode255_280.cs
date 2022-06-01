using Essentium3D.HAL.Builder.Data;
using Essentium3D.Hse.Models;

namespace Essentium3D.Hse280.Models
{
    /// <summary>
    /// Sets Flash Fuse power.
    /// </summary>
    public class Mcode255_280 : McodeRequestSet
    {
        public Mcode255_280()
        {
            var registers = DataManager.Instance.Registers280.Controller101;
            var gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(registers.MCODE_REQUEST_FF);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(registers.MCODE_SETPOINT_FF));
            SetPointReg.Add('P', gcu.GetRegisterIntFromString(registers.MCODE_SETPOINT_POT_FF));
        }
    }
}
