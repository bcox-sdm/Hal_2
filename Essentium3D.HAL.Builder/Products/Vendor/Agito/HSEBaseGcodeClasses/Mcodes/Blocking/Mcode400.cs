using Essentium3D.Agito.Core.Segments;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSEBaseGcodeClasses.Mcodes.Blocking
{
    /// <summary>
    /// Finish Moves
    /// </summary>
    public class Mcode400 : McodeBlocking
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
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
