using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Models;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models
{
    public class TCode0 : TCodeBase
    {
        public Registers RegistersDeD { get; } = new Registers();

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;
            var gcu = new GCodeUtilities();

            int activeHead = node.Code;
            int activeHeadReg = gcu.GetRegisterIntFromString(RegistersDeD.Controller101.ACTIVE_TOOL_HEAD);
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(ArrayType.GenData, activeHeadReg, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());

            /*
            Register registerMotionMode = (toolHeads[activeHead].Extruder as AgitoExtruder).CncMotionMode;
            Register registerExtRatio = (toolHeads[activeHead].Extruder as AgitoExtruder).CncRatio;

            // Set Eratio to 0 to avoid unwanted motion
            gcu.SetERatio(result, registerExtRatio, 0, activeHead, cs); // ask jorge Keep?

            //Recover Extruder Sync as Default
            result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerMotionMode.ArrayType,
                       registerMotionMode.Index,
                       (int)ExtruderMotionModeType.SYNC,
                       registerMotionMode.PortId));
            result.Add(CNCSegmentTypes.Get_T12_WaitUsingArray(
                            registerMotionMode.ArrayType,
                            registerMotionMode.Index,
                            TriggerType.EqualTo,
                            (int)ExtruderMotionModeType.STANDBY,
                            registerMotionMode.PortId));
            */

            return result;
        }
    }
}
