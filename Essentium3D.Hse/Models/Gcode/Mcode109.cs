using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets Hozzle temp.
    /// </summary>
    public class Mcode109 : Mcode
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        public Mcode109(List<AgitoToolheadBase> toolHeads)
        {
            // Instantiate this Mcodes RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head. 
            foreach (AgitoToolheadBase toolHead in toolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;
                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = toolHead.ID;
                requestSetParameters.Blocking = true;
                requestSetParameters.RequestRegister = heaterAxis.Reg_TemperatureSetFlag;
                requestSetParameters.SetpointRegister = heaterAxis.Reg_TemperatureReference;

                RequestSetParameterList.Add(requestSetParameters);
            }
        }

        /// <summary>
        /// Updates the request and setpoint values as read in from the Gcode.
        /// Segments will be generated in the base._convert() method using data stored in RequestSetpoint List.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <param name="conversionState"></param>
        /// <returns></returns>
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                // Update request setpoint for S argument, per head, with new request and setpoint values. 
                ArgumentsRequestSetParams('S', toolHead.ID).RequestValue = 1;
                ArgumentsRequestSetParams('S', toolHead.ID).SetpointValue = (int)((node.Machine.ExtruderTemp + toolHead.Offsets[3]) * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER);
            }

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, toolHeads, conversionState);

            // This wait segment needs to come after the base._convert() so that we add the segment that sets
            // the waiting register before adding the wait segment. 
            //-------- Generate extra wait segment for above temp ---------//
            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;
                Register registerAboveTemp = heaterAxis.Reg_AboveTemperature;

                T9WriteToArray resetAboveTemp = new T9WriteToArray(registerAboveTemp.ArrayType, registerAboveTemp.Index, AuxiliaryConstants.RESET_TEMP_FLAG);

                CNCSegment waitTemp = CNCSegmentTypes.Get_T12_WaitUsingArray(
                    registerAboveTemp.ArrayType,
                    registerAboveTemp.Index,
                    TriggerType.EqualTo,
                    AuxiliaryConstants.ABOVE_TEMP_FLAG,
                    registerAboveTemp.PortId);

                result.Add(resetAboveTemp.GetSegment()); // Add the reset to wait segment for above temp.
                result.Add(waitTemp); // Add the extra wait segment for above temp. 
            }
            //------------------------------------------------------------//

            return result;
        }
    }
}
