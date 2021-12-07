using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// Sets IR1 temp and waits until it reaches temp
    /// </summary>
    public class Mcode191 : McodeRequestSetBlocking
    {
        public Mcode191()
        {
            GCodeUtilities gcu = new GCodeUtilities();

            RequestReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_REQUEST_IR1);
            SetReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_IR1);
        }
    }
}
