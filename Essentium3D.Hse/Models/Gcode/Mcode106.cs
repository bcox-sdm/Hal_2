using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Turn on one of the fans and set its speed.
    /// M106 [S<speed>]
    /// </summary>
    public class Mcode106 : Mcode
    {
        readonly RegistersCommon101 registers = new RegistersCommon101();
        override protected bool HeadSpecificMcode { get; set; } = true; // Used in the base Mcode class

        public Mcode106(List<AgitoToolheadBase> toolHeads)
        {
            // Instantiate this Mcodes RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head. 
            foreach (AgitoToolheadBase toolHead in toolHeads)
            {
                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = toolHead.ID;
                switch (toolHead.ID)
                {
                    case ToolHeadId.T0:
                        requestSetParameters.RequestRegister = new Register(registers.PART_FAN_T0_ENABLE);// Enable registers is used as request
                        requestSetParameters.SetpointRegister = new Register(registers.PART_FAN_T0_DUTY);
                        break;
                    case ToolHeadId.T1:

                        requestSetParameters.RequestRegister = new Register(registers.PART_FAN_T1_ENABLE); // Enable registers is used as request
                        requestSetParameters.SetpointRegister = new Register(registers.PART_FAN_T1_DUTY);
                        break;
                    case ToolHeadId.NoHead:
                        break;
                    default:
                        break;
                }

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
            List<CNCSegment> result;
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            int fanSpeed = 255;

            if (node.Arguments.ContainsKey('S'))
            {
                fanSpeed = (int)node.Arguments['S'];
                fanSpeed = Math.Max(fanSpeed, 0);
                fanSpeed = Math.Min(fanSpeed,255);
            }

            if (node.Arguments.ContainsKey('T'))
            {
                involvedToolHeads.Clear();
                involvedToolHeads.Add(toolHeads[(int)node.Arguments['T']]);
            }

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                // Update request setpoint for S argument, per head, with new request and setpoint values. 
                ArgumentsRequestSetParams('S', toolHead.ID).RequestValue = 1;
                ArgumentsRequestSetParams('S', toolHead.ID).SetpointValue = fanSpeed * 100 / 255; // Convert to 0 - 100
            }

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, toolHeads, conversionState);

            return result;
        }
    }
}
