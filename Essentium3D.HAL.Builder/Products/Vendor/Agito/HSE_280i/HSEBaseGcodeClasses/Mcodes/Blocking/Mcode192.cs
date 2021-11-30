using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Blocking.Mcodes
{
    /// <summary>
    /// Sets IR2 temp and waits until it reaches temp
    /// </summary>
    public class Mcode192 : McodeRequestSetBlocking
    {
        public Mcode192()
        {
            RequestReg = Controller101_Registers.GetRegisterIntFromString(Controller101_Registers.MCODE_REQUEST_IR2);
            SetReg = Controller101_Registers.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_IR2);
        }
    }
}
