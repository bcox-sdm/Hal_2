using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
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

        protected override bool Blocking { get; set; } = false;

        public Mcode106(List<AgitoToolheadBase> toolHeads)
        {
            // Instantiate this Mcodes RequestSetParameterList
            RequestSetParameterList = new List<RequestSetParameters>();

            // Populate the RequestSetParameterList with this MCodes possible request sets. One per argument per head. 
            foreach (AgitoToolheadBase toolHead in toolHeads)
            {
                SlowPWM partFan = (SlowPWM)toolHead.PartFan;

                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = toolHead.ID;
                requestSetParameters.RequestRegister = partFan.getRegEnable();
                requestSetParameters.SetpointRegister = partFan.getRegDutyCycle();

                RequestSetParameterList.Add(requestSetParameters);
            }

            RequestRegister = new Register(registers.MCODE_REQUEST_BED);
            SetpointRegister = new Register(registers.MCODE_SETPOINT_BED);
        }
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List.
            var cs = conversionState as ConversionStateBase;
            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result;
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                // Update request setpoint for S argument, per head, with new request and setpoint values. 
                RequestSetParameterList.Find(x => x.CodeChar == 'S' && x.ToolheadId == toolHead.ID).RequestValue = 1;
                RequestSetParameterList.Find(x => x.CodeChar == 'S' && x.ToolheadId == toolHead.ID).SetpointValue = node.Machine.FanSpeed * 100 / 255; ;
            }
            #endregion

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, toolHeads, conversionState);

            return result;
        }
    }
}
