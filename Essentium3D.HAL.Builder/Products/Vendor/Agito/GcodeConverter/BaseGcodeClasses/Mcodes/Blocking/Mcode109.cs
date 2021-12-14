using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// Sets Hozzle temp.
    /// </summary>
    public class Mcode109 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            GCodeUtilities gcu = new GCodeUtilities();

            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolhead> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;
                Register registerTempRef = heaterAxis.Reg_TemperatureReference;
                Register registerTempSetFlag = heaterAxis.Reg_TemperatureSetFlag;
                double[] offsets = toolHead.Offsets;

                T9WriteToArray setTemp = new T9WriteToArray(registerTempRef.ArrayType, registerTempRef.Index,
                    (int)((node.Machine.ExtruderTemp + offsets[3]) * AuxiliaryConstants.C_TO_milliC_MULTIPLIER), registerTempRef.PortId);
                result.Add(setTemp.GetSegment());

                T9WriteToArray setFlag = new T9WriteToArray(registerTempSetFlag.ArrayType, registerTempSetFlag.Index, 1, registerTempRef.PortId);
                result.Add(setFlag.GetSegment());

                //TODO: Actually implement M109
            }

            return result;
        }
    }
}
