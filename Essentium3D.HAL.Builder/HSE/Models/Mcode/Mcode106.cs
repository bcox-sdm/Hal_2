using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Models;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Turn on one of the fans and set its speed.
    /// M106 [S<speed>]
    /// </summary>
    public class Mcode106 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            GCodeUtilities gcu = new GCodeUtilities();
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                SlowPWM partFan = (SlowPWM)toolHead.PartFan;
                Register regEnable = partFan.getRegEnable();
                Register refDutyCycle = partFan.getRegDutyCycle();

                T9WriteToArray enableFan = new T9WriteToArray(regEnable.ArrayType, regEnable.Index, (int)ON_OFF.ON, regEnable.PortId);
                result.Add(enableFan.GetSegment());

                int normDuty = node.Machine.FanSpeed * 100 / 255;
                T9WriteToArray setDuty = new T9WriteToArray(refDutyCycle.ArrayType, refDutyCycle.Index, normDuty, refDutyCycle.PortId);
                result.Add(setDuty.GetSegment());
            }

            return result;
        }
    }
}
