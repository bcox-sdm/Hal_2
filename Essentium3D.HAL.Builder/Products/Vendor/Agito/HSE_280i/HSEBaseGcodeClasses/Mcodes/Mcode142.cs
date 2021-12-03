using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.HSEBaseGcodeClasses.Mcodes
{
    /// <summary>
    /// Sets IR2 Temp
    /// </summary>
    public class Mcode142 : McodeRequestSet
    {
        public Mcode142()
        {
            RequestReg = Controller101_Registers.GetRegisterIntFromString(Controller101_Registers.MCODE_REQUEST_IR2);
            SetReg = Controller101_Registers.GetRegisterIntFromString(Controller101_Registers.MCODE_SETPOINT_IR2);
        }
    }
}
