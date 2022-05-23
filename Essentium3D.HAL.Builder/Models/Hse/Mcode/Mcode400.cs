using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Domain;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Finish Moves
    /// </summary>
    public class Mcode400 : Mcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            List<CNCSegment> result = new List<CNCSegment>();

            GCodeUtilities gcu = new GCodeUtilities();

            List<AgitoToolheadBase> involvedToolHeads = gcu.GetInvolvedToolHeads(node, toolHeads, cs);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                Register registerExtTarget = eAxis.CncTarget;
                Register registerMotionMode = eAxis.CncMotionMode;
                Register registerExtSpeed = eAxis.CncSpeed;

                // Delete this once you have the implementation on UP side as well. - Alexi

                // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                CNCSegment waitExtruder = CNCSegmentTypes.Get_T12_WaitUsingArray(registerExtTarget.ArrayType,
                            registerMotionMode.Index,
                            TriggerType.EqualTo,
                            (int)ExtruderMotionModeType.STANDBY,
                            cncAxisId: registerExtTarget.PortId);
                result.Add(waitExtruder);
            }

            return result;
        }
    }
}
