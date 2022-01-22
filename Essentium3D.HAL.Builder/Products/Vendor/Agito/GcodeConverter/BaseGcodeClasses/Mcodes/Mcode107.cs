using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes
{
    /// <summary>
    /// Turn off one of the fans. If no fan index is given, the print cooling fan.
    /// </summary>
    public class Mcode107 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolhead280> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, conversionState);

            foreach (AgitoToolhead280 toolHead in involvedToolHeads)
            {
                SlowPWM partFan = (SlowPWM)toolHead.PartFan;
                Register regEnable = partFan.getRegEnable();

                T9WriteToArray enableFan = new T9WriteToArray(regEnable.ArrayType, regEnable.Index, (int)ON_OFF.OFF, regEnable.PortId);
                result.Add(enableFan.GetSegment());
            }
            return result;
        }
    }
}
