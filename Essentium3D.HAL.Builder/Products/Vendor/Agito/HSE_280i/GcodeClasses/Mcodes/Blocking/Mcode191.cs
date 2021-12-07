using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSEBaseGcodeClasses.Mcodes.Blocking;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSEBaseGcodeClasses;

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
