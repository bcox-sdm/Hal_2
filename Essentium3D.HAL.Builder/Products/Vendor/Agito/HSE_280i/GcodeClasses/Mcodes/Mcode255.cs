using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes
{
    /// <summary>
    /// Sets Flash Fuse power.
    /// </summary>
    public class Mcode255 : McodeRequestSet
    {
        public Mcode255()
        {
            GCodeUtilities gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_REQUEST_FF);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_FF));
            SetPointReg.Add('P', gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_POT_FF));
        }
    }
}
