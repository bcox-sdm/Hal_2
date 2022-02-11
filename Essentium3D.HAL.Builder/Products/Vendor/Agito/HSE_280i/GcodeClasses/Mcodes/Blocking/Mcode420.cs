using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Registers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.GcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// Swaps between Error maps. 
    /// L argument represents the head of the error map we swap to.
    /// </summary>
    public class Mcode420 : McodeRequestSetBlocking
    {
        public Mcode420()
        {
            GCodeUtilities gcu = new GCodeUtilities();

            // Define request register.
            RequestReg = gcu.GetRegisterIntFromString(Controller101_Registers.ERR_MAP_SWAP_ACTIVE);

            // Define a dictionary of arguments for this Mcode and their corresponding setpoint registers. 
            SetPointReg.Add('L', gcu.GetRegisterIntFromString(Controller101_Registers.ERRMAP_TOOLHEAD));
        }
    }
}
