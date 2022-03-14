using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using System;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.GcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// Sets IR2 temp and waits until it reaches temp
    /// </summary>
    public class Mcode192 : McodeRequestSetBlocking
    {
        public Mcode192()
        {
            GCodeUtilities gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_REQUEST_IR2);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('S', gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_IR2));
        }
        
    }
}
