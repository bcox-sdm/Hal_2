using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Gnode;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class TCode1 : TCodeBase
    {
        public Registers Registers240 { get; } = new Registers();
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;
             

            int activeHead = node.Code;
            List<CNCSegment> result = new List<CNCSegment>();

            // Safely park the toolhead before initiating the swap
            result.AddRange(GetParkSegmentsForToolhead(activeHead, toolHeads, cs));

            var activeHeadReg = new Register(Registers240.Controller101.ACTIVE_TOOL_HEAD);
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(activeHeadReg.ArrayType, activeHeadReg.Index, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());

            //--------------------------- Head swap code -----------------------//

            Register registerMotionMode = (toolHeads[activeHead].Extruder as AgitoExtruder).CncMotionMode;
            Register registerExtRatio = (toolHeads[activeHead].Extruder as AgitoExtruder).CncRatio;

            // Set Eratio to 0 to avoid unwanted motion
            conversionState.SetERatio(result, registerExtRatio, 0, activeHead); 

            Register StartPrintMode_Register;
            switch (activeHead)
            {
                case 0:
                default:
                    StartPrintMode_Register = new Register(Registers240.Controller101.T0_StartPrintMode);
                    break;
                case 1:
                    StartPrintMode_Register = new Register(Registers240.Controller101.T1_StartPrintMode);
                    break;
            }

            result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(StartPrintMode_Register.ArrayType, StartPrintMode_Register.Index, 1, StartPrintMode_Register.PortId));
            result.Add(CNCSegmentTypes.Get_T12_WaitUsingArray(StartPrintMode_Register.ArrayType, StartPrintMode_Register.Index, TriggerType.EqualTo, 0, StartPrintMode_Register.PortId));

            //Recover Extruder Sync as Default
            result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerMotionMode.ArrayType,
                       registerMotionMode.Index,
                       (int)ExtruderMotionModeType.ENABLE,
                       registerMotionMode.PortId));
            result.Add(CNCSegmentTypes.Get_T12_WaitUsingArray(
                            registerMotionMode.ArrayType,
                            registerMotionMode.Index,
                            TriggerType.EqualTo,
                            (int)ExtruderMotionModeType.STANDBY,
                            registerMotionMode.PortId));

            // Finally enable the bed map for the tool that was just activated
            result.AddRange(GetEnableTopoSegmentsForToolhead(activeHead));

            return result;
        }
    }
}
