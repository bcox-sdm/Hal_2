using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// Sets bed temp and waits until it reaches temp
    /// </summary>
    public class Mcode190 : McodeRequestSetBlocking
    {
        public Mcode190()
        {
            GCodeUtilities gcu = new GCodeUtilities();

            RequestReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_REQUEST_BED);
            SetReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_BED);
        }
    }
}
