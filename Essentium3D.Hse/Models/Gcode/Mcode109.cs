using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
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
            //foreach (var toolHead in toolHeads)
            //{
            //    var heaterAxis = (AgitoHeater)toolHead.Heater;

            //    var requestSetParametersS = new RequestSetParameters();
            //    requestSetParametersS.CodeChar = 'S';
            //    requestSetParametersS.ToolheadId = toolHead.ID;
            //    requestSetParametersS.Blocking = true;
            //    requestSetParametersS.RequestRegister = heaterAxis.Reg_TemperatureSetFlag;
            //    requestSetParametersS.SetpointRegister = heaterAxis.Reg_TemperatureReference;
            //    RequestSetParameterList.Add(requestSetParametersS);

            //    var requestSetParametersR = new RequestSetParameters();
            //    requestSetParametersR.CodeChar = 'R';
            //    requestSetParametersR.ToolheadId = toolHead.ID;
            //    requestSetParametersR.Blocking = true;
            //    requestSetParametersR.RequestRegister = heaterAxis.Reg_TemperatureSetFlag;
            //    requestSetParametersR.SetpointRegister = heaterAxis.Reg_TemperatureReference;
            //    RequestSetParameterList.Add(requestSetParametersR);
            //}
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
             
            var result = new List<CNCSegment>();
            var postCommands = new List<CNCSegment>();
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);

            int aboveOrBelowTempFlag;
            if (node.Arguments.ContainsKey('S'))
            {
                aboveOrBelowTempFlag = AuxiliaryConstants.ABOVE_TEMP_FLAG;
            }
            else if (node.Arguments.ContainsKey('R'))
            {
                aboveOrBelowTempFlag = AuxiliaryConstants.BELOW_TEMP_FLAG;
            }
            else
            {
                Logger.WriteInfo("WARNING: M109 does not contain an argument for temperature");
                return result;
            }



            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                var heaterAxis = (AgitoHeater)toolHead.Heater;
                var tempRefRegister = heaterAxis.Reg_TemperatureReference;
                var setFlagRegister = heaterAxis.Reg_TemperatureSetFlag;
                var registerTemp = heaterAxis.Reg_Temperature;
                var aboveTempRegister = heaterAxis.Reg_AboveTemperature;
                double[] offsets = toolHead.Offsets;

                // Set new tempRef and reset Above temp flag
                var setTemp = CNCSegmentTypes.Get_T9_WriteToUserArray(
                    tempRefRegister.ArrayType, 
                    tempRefRegister.Index, 
                    (int)(node.Machine.ExtruderTemp + offsets[3]) * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER,
                    tempRefRegister.PortId);
                result.Add(setTemp);

                var resetAboveTemp = CNCSegmentTypes.Get_T9_WriteToUserArray(
                    aboveTempRegister.ArrayType, 
                    aboveTempRegister.Index, 
                    AuxiliaryConstants.RESET_TEMP_FLAG, 
                    aboveTempRegister.PortId);
                result.Add(resetAboveTemp);

                var setFlag = CNCSegmentTypes.Get_T9_WriteToUserArray(
                    setFlagRegister.ArrayType, 
                    setFlagRegister.Index,
                    1, 
                    tempRefRegister.PortId);
                result.Add(setFlag);

                // Add this later after setting temp refs for each toolhead
                var waitTemp = CNCSegmentTypes.Get_T12_WaitUsingArray(
                    aboveTempRegister.ArrayType, 
                    aboveTempRegister.Index, 
                    TriggerType.EqualTo, 
                    aboveOrBelowTempFlag, 
                    aboveTempRegister.PortId);

                postCommands.Add(waitTemp);
            }

            // Add delay to wait for user programs response
            var delay = CNCSegmentTypes.Get_T4_DelaySegment(100); //Wait for command
            result.Add(delay);

            // Add wait for above temps
            result.AddRange(postCommands);

            //------------------------------------------------------------//

            return result;
        }
    }
}
