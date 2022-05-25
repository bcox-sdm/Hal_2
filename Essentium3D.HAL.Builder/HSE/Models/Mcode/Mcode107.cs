using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Models;
using System.Collections.Generic;


namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Turn off one of the fans. If no fan index is given, the print cooling fan.
    /// </summary>
    public class Mcode107 : Mcode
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

                T9WriteToArray enableFan = new T9WriteToArray(regEnable.ArrayType, regEnable.Index, (int)ON_OFF.OFF, regEnable.PortId);
                result.Add(enableFan.GetSegment());
            }
            return result;
        }
    }
}
