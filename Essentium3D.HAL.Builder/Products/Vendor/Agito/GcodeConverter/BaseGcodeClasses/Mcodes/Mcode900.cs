using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes
{
    /// <summary>
    /// Sets Kfactor
    /// </summary>
    public class Mcode900 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolhead280> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, conversionState);

            foreach (AgitoToolhead280 toolHead in involvedToolHeads)
            {
                AgitoExtruder extruder = (AgitoExtruder)toolHead.Extruder;
                Register kValue = extruder.CncKValue;

                T9WriteToArray setKFactor = new T9WriteToArray(kValue.ArrayType, kValue.Index, (int)(node.Machine.KValue * AuxiliaryConstants.K_VALUE_MULTIPLIER), kValue.PortId);
                result.Add(setKFactor.GetSegment());
            }

            return result;
        }
    }
}
