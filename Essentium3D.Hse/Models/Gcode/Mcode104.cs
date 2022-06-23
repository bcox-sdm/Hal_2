using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Sets Hozzle temp.
    /// </summary>
    public class Mcode104 : Mcode
    {
        protected override bool Blocking { get; set; } = false;

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            #region Define Mcode registers and values
            // Defines registers and mcode specific conversions to the setpoint value. 
            // Segments will be generated in the base._convert() method using data stored in RequestSetpoint List. 
            var cs = conversionState as ConversionStateBase;
            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result;
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);
            RequestSetParameterList.Clear();  // Clear elements otherwise you will stack your new commands on the ones from the last call to the mcode. 

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;

                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = toolHead.ID;
                requestSetParameters.RequestRegister = heaterAxis.Reg_TemperatureSetFlag;
                requestSetParameters.RequestValue = 1;
                requestSetParameters.SetpointRegister = heaterAxis.Reg_TemperatureReference;
                requestSetParameters.SetpointValue = (int)((node.Machine.ExtruderTemp + toolHead.Offsets[3]) * AuxiliaryConstants.C_TO_MILLI_C_MULTIPLIER);

                RequestSetParameterList.Add(requestSetParameters);
            }
            #endregion

            // Generates segments based on defined registers and values from above. 
            return result = base._convert(node, toolHeads, conversionState);
        }
    }
}
