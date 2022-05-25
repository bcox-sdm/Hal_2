using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Swaps between Error maps. 
    /// L argument represents the head of the error map we swap to.
    /// </summary>
    public class Mcode420 : McodeRequestSetBlocking
    {
        public Mcode420()
        {
            var registers = new RegistersCommon101();
            var gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(registers.ERR_MAP_SWAP_ACTIVE);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('L', gcu.GetRegisterIntFromString(registers.ERRMAP_TOOLHEAD));
        }
    }
}
