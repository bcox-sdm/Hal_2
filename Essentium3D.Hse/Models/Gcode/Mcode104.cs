using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using System;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets Hozzle temp.
    /// </summary>
    public class Mcode104 : McodeBase
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        public Mcode104(List<IHsehead> toolHeads)
        {
            // Instantiate this Mcodes RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParametersBase>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head. 
            foreach (var toolHead in toolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;

                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = (int)toolHead.ID;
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
        protected override List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState)
        {
            var toolHeads = conversionState.ToolHeads;
            List<CNCSegment> result;
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);

            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                // Update request setpoint for S argument, per head, with new request and setpoint values. 
                ArgumentsRequestSetParams('S', toolHeadId).RequestValue = 1;
                ArgumentsRequestSetParams('S', toolHeadId).SetpointValue = (int)((node.Machine.ExtruderTemp + toolHead.Offsets[3]) * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER);
            }

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, conversionState);

            return result;
        }
    }
}
