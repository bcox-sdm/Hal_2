using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSEBaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSEBaseGcodeClasses.Mcodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes
{
    /// <summary>
    /// Sets IR2 Temp
    /// </summary>
    public class Mcode142 : McodeRequestSet
    {
        public Mcode142()
        {
            GCodeUtilities gcu = new GCodeUtilities();

            RequestReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_REQUEST_IR2);
            SetReg = gcu.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_IR2);
        }
    }
}
