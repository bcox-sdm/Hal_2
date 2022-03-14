using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Tcodes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.Registers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.GcodeClasses.Tcodes
{
    class Tcode0 : Tcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            GCodeUtilities gcu = new GCodeUtilities();

            int activeHead = node.Code;
            int activeHeadReg = gcu.GetRegisterIntFromString(Controller101_Registers.ACTIVE_TOOL_HEAD);
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(ArrayType.GenData, activeHeadReg, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());

            //--------------------------- Head swap code -----------------------//

            Register registerMotionMode = toolHeads[activeHead]._extruder.CncMotionMode;
            Register registerExtRatio = toolHeads[activeHead]._extruder.CncRatio;

            // Set Eratio to 0 to avoid unwanted motion
            gcu.SetERatio(result, registerExtRatio, 0, activeHead, conversionState); // ask jorge Keep?

            Register StartPrintMode_Register;
            switch (activeHead)
            {
                case 0:
                default:
                    StartPrintMode_Register = new Register(Controller101_Registers.T0_StartPrintMode);
                    break;
                case 1:
                    StartPrintMode_Register = new Register(Controller101_Registers.T1_StartPrintMode);
                    break;
            }

            result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(StartPrintMode_Register.ArrayType, StartPrintMode_Register.Index, 1, StartPrintMode_Register.PortId));
            result.Add(CNCSegmentTypes.Get_T12_WaitUsingArray(StartPrintMode_Register.ArrayType, StartPrintMode_Register.Index, TriggerType.EqualTo, 0, StartPrintMode_Register.PortId));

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

            return result;
        }
    }
}
