using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using System;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Turn off the part fans.
    /// (Must be machine specific Mcode because the registers are different.) 
    /// </summary>
    public class Mcode107 : Mcode
    {
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        public Mcode107(List<AgitoToolheadBase> toolHeads)
        {
            // Instantiate this Mcodes RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head. 
            foreach (AgitoToolheadBase toolHead in toolHeads)
            {
                AgitoSlowPwm partFan = (AgitoSlowPwm)toolHead.PartFan;

                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = (int)toolHead.ID;
                requestSetParameters.RequestRegister = partFan.getRegEnable();
                requestSetParameters.SetpointRegister = partFan.getRegDutyCycle();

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
            
            List<CNCSegment> result;
            // Get involved Tool Heads depending of Print Mode
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);

            // Buffer Motions
            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                // Update request setpoint for S argument, per head, with new request and setpoint values. 
                ArgumentsRequestSetParams('S', toolHeadId).RequestValue = 1;
                ArgumentsRequestSetParams('S', toolHeadId).SetpointValue = (int)ON_OFF.OFF;
            }

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, toolHeads, conversionState);

            return result;
        }
    }
}