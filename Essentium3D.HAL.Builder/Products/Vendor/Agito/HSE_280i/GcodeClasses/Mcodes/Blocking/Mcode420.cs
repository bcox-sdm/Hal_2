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

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// Swaps between Error maps. 
    /// L argument represents the head of the error map we swap to.
    /// </summary>
    public class Mcode420 : McodeBlocking
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            GCodeUtilities gcu = new GCodeUtilities();

            List<CNCSegment> result = new List<CNCSegment>();
            int regInt = gcu.GetRegisterIntFromString(Controller101_Registers.ERRMAP_TOOLHEAD);
            double mapNum = node.Arguments['L'].Value;
            T9WriteToArray writeToolHeadReg = new T9WriteToArray(ArrayType.GenData, regInt, (int)mapNum); // Write flag to start error map swap in routines UP.
            result.Add(writeToolHeadReg.GetSegment());

            return result;
        }
    }
}
