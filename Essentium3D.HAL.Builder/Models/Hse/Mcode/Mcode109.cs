using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;

using System.Collections.Generic;


namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Sets Hozzle temp.
    /// </summary>
    public class Mcode109 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            GCodeUtilities gcu = new GCodeUtilities();

            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;
                Register registerTempRef = heaterAxis.Reg_TemperatureReference;
                Register registerTempSetFlag = heaterAxis.Reg_TemperatureSetFlag;
                Register registerAboveTemp = heaterAxis.Reg_AboveTemperature;
                double[] offsets = toolHead.Offsets;

                T9WriteToArray setTemp = new T9WriteToArray(registerTempRef.ArrayType, registerTempRef.Index,
                    (int)((node.Machine.ExtruderTemp + offsets[3]) * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER), registerTempRef.PortId);

                result.Add(setTemp.GetSegment());

                T9WriteToArray setFlag = new T9WriteToArray(registerTempSetFlag.ArrayType, registerTempSetFlag.Index, 1, registerTempRef.PortId);

                result.Add(setFlag.GetSegment());

                // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                CNCSegment waitSetFlag = CNCSegmentTypes.Get_T12_WaitUsingArray(
                    registerTempSetFlag.ArrayType,
                    registerTempSetFlag.Index,
                    TriggerType.EqualTo,
                    0,
                    registerTempSetFlag.PortId);

                result.Add(waitSetFlag);

                // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                CNCSegment waitTemp = CNCSegmentTypes.Get_T12_WaitUsingArray(
                    registerAboveTemp.ArrayType,
                    registerAboveTemp.Index,
                    TriggerType.EqualTo,
                    AuxiliaryConstants.ABOVE_TEMP_FLAG,
                    registerAboveTemp.PortId);

                result.Add(waitTemp);
            }

            return result;
        }
    }
}
