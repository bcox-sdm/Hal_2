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
            foreach (var toolHead in toolHeads)
            {
                var heaterAxis = (AgitoHeater)toolHead.Heater;
                var requestSetParameters = new RequestSetParameters();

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
            var gcu = new GCodeUtilities();
            var result = new List<CNCSegment>();
            var involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);
            /*
            foreach (var toolHead in involvedToolHeads)
            {
                // Update request setpoint for S argument, per head, with new request and setpoint values. 
                ArgumentsRequestSetParams('S', toolHead.ID).RequestValue = 1;
                ArgumentsRequestSetParams('S', toolHead.ID).SetpointValue = (int)((node.Machine.ExtruderTemp + toolHead.Offsets[3]) * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER);
            }

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, toolHeads, conversionState);
            */




            // This wait segment needs to come after the base._convert() so that we add the segment that sets
            // the waiting register before adding the wait segment. 
            //-------- Generate extra wait segment for above temp ---------//

            foreach (var toolHead in involvedToolHeads)
            {
                var heaterAxis = (AgitoHeater)toolHead.Heater;
                var tempRefRegister = heaterAxis.Reg_TemperatureReference;
                var setFlagRegister = heaterAxis.Reg_TemperatureSetFlag;
                var registerTemp = heaterAxis.Reg_Temperature;
                var aboveTempRegister = heaterAxis.Reg_AboveTemperature;
                double[] offsets = toolHead.Offsets;

                // Set new tempRef and reset Above temp flag
                var setTemp = CNCSegmentTypes.Get_T9_WriteToUserArray(tempRefRegister.ArrayType, tempRefRegister.Index,
                                                                    (int)(node.Machine.ExtruderTemp + offsets[3]) * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER,
                                                                    tempRefRegister.PortId);
                var resetAboveTemp = CNCSegmentTypes.Get_T9_WriteToUserArray(aboveTempRegister.ArrayType, aboveTempRegister.Index,
                                                                    AuxiliaryConstants.RESET_TEMP_FLAG, aboveTempRegister.PortId);  
                var setFlag = CNCSegmentTypes.Get_T9_WriteToUserArray(setFlagRegister.ArrayType, setFlagRegister.Index, 1, tempRefRegister.PortId);
                var delay = CNCSegmentTypes.Get_T4_DelaySegment(100); //Wait for command
                var waitTemp = CNCSegmentTypes.Get_T12_WaitUsingArray(aboveTempRegister.ArrayType, aboveTempRegister.Index, TriggerType.EqualTo, AuxiliaryConstants.ABOVE_TEMP_FLAG, aboveTempRegister.PortId);
                var commands = new List<CNCSegment> { setTemp, resetAboveTemp, setFlag, delay, waitTemp };
                result.AddRange(commands);
            }
            //------------------------------------------------------------//

            return result;
        }
    }
}
