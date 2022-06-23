using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Turn off the part fans.
    /// </summary>
    public class Mcode107 : Mcode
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
                SlowPWM partFan = (SlowPWM)toolHead.PartFan;

                RequestSetParameters requestSetParameters = new RequestSetParameters();

                requestSetParameters.CodeChar = 'S';
                requestSetParameters.ToolheadId = toolHead.ID;
                requestSetParameters.RequestRegister = partFan.getRegEnable();
                requestSetParameters.RequestValue = 1;
                requestSetParameters.SetpointRegister = partFan.getRegDutyCycle();
                requestSetParameters.SetpointValue = (int)ON_OFF.OFF;

                RequestSetParameterList.Add(requestSetParameters);
            }
            #endregion

            // Generates segments based on defined registers and values from above. 
            result = base._convert(node, toolHeads, conversionState);

            return result;
            
        }
    }
}