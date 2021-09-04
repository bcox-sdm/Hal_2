using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using System.Collections.Generic;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands
{
    public class MCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<AgitoToolhead> ToolHeads;
        private ConversionState _conversionState;
        public MCommand(Gnode.Gnode node, List<AgitoToolhead> product, ConversionState conversionState)
        {
            _Node = node;
            ToolHeads = product;
            _conversionState = conversionState;
        }

        public List<CNCSegment> Parse()
        {
            switch (_Node.Code)
            {
                case 104:
                    return Parse_M104(_Node, ToolHeads);
                case 106:
                    return Parse_M106(_Node, ToolHeads);
                case 107:
                    return Parse_M107(_Node, ToolHeads);
                case 109:
                    return Parse_M109(_Node, ToolHeads);
                case 140:
                case 141:
                case 142:
                    return Parse_M14x(_Node, ToolHeads);
                case 190:
                case 191:
                case 192:
                    return Parse_M19x(_Node, ToolHeads);
                case 205:
                    return Parse_M205(_Node, ToolHeads);
                case 255:
                    return Parse_M255(_Node, ToolHeads);
                case 400:
                    return Parse_M400(_Node, ToolHeads);
                case 420:
                    return Parse_M420(_Node, ToolHeads);
                case 605:
                    return Parse_M605(_Node, ToolHeads);
                case 900:
                    return Parse_M900(_Node, ToolHeads);
            }
            return null;
        }

        

        /// <summary>
        /// Turn off one of the fans. If no fan index is given, the print cooling fan.
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        private List<CNCSegment> Parse_M107(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, _conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {
                SlowPWM partFan = (SlowPWM)toolHead.PartFan;
                Register regEnable = partFan.getRegEnable();

                T9WriteToArray enableFan = new T9WriteToArray(regEnable.ArrayType, regEnable.Index, (int)ON_OFF.OFF, regEnable.PortId);
                result.Add(enableFan.GetSegment());
            }
            return result;
        }

        /// <summary>
        /// Turn on one of the fans and set its speed.
        /// M106 [S<speed>]
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        private List<CNCSegment> Parse_M106(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {

            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, _conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {
                SlowPWM partFan = (SlowPWM)toolHead.PartFan;
                Register regEnable = partFan.getRegEnable();
                Register refDutyCycle = partFan.getRegDutyCycle();

                T9WriteToArray enableFan = new T9WriteToArray(regEnable.ArrayType, regEnable.Index, (int)ON_OFF.ON, regEnable.PortId);
                result.Add(enableFan.GetSegment());

                int normDuty = (int)(node.Machine.FanSpeed * 100 / 255);
                T9WriteToArray setDuty = new T9WriteToArray(refDutyCycle.ArrayType, refDutyCycle.Index, normDuty, refDutyCycle.PortId);
                result.Add(setDuty.GetSegment());
            }

            return result;
        }

        

        private List<CNCSegment> Parse_M104(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, _conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;
                Register registerTempRef = heaterAxis.Reg_TemperatureReference;
                Register registerTempSetFlag = heaterAxis.Reg_TemperatureSetFlag;
                double[] offsets = toolHead.Offsets;

                T9WriteToArray setTemp = new T9WriteToArray(registerTempRef.ArrayType, registerTempRef.Index,
                    (int)((node.Machine.ExtruderTemp + offsets[3]) * AuxiliaryConstants.C_TO_milliC_MULTIPLIER), registerTempRef.PortId);
                result.Add(setTemp.GetSegment());
                
                T9WriteToArray setFlag = new T9WriteToArray(registerTempSetFlag.ArrayType, registerTempSetFlag.Index, 1, registerTempRef.PortId);
                result.Add(setFlag.GetSegment());
            }
            

            return result;
        }

        private List<CNCSegment> Parse_M109(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            List<CNCSegment> postCommands = new List<CNCSegment>();

            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, _conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {
                AgitoHeater heaterAxis = (AgitoHeater)toolHead.Heater;
                Register registerTempRef = heaterAxis.Reg_TemperatureReference;
                Register registerTempSetFlag = heaterAxis.Reg_TemperatureSetFlag;
                Register registerTemp = heaterAxis.Reg_Temperature;
                Register registerAboveTemp = heaterAxis.Reg_AboveTemperature;
                double[] offsets = toolHead.Offsets;

                CNCSegment setTemp = CNCSegmentTypes.Get_T17_MultipleWriteToArray(
                     registerTempRef.ArrayType,
                    registerTempRef.Index - 1,
                    new int[] { 0, (int)(node.Machine.ExtruderTemp + offsets[3]) * AuxiliaryConstants.C_TO_milliC_MULTIPLIER, 0, AuxiliaryConstants.RESET_TEMP_FLAG }, // 0: is due reserved for cncCommands, last 1 is to reset above temperature
                    registerTempRef.PortId);
                result.Add(setTemp);

                T9WriteToArray setFlag = new T9WriteToArray(registerTempSetFlag.ArrayType, registerTempSetFlag.Index, 1, registerTempRef.PortId);
                result.Add(setFlag.GetSegment());

                // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                CNCSegment waitSetFlag = CNCSegmentTypes.Get_T12_WaitUsingArray(
                    registerTempSetFlag.ArrayType,
                    registerTempSetFlag.Index,
                    TriggerType.EqualTo,
                    0,
                    registerTempSetFlag.PortId);

                postCommands.Add(waitSetFlag);

                // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                CNCSegment waitTemp = CNCSegmentTypes.Get_T12_WaitUsingArray(
                    registerAboveTemp.ArrayType,
                    registerAboveTemp.Index,
                    TriggerType.EqualTo,
        AuxiliaryConstants.ABOVE_TEMP_FLAG,
                    registerAboveTemp.PortId);

                postCommands.Add(waitTemp);
            }
        
            // Add post commands (E only motion waits, others)
            result.AddRange(postCommands);
            
            return result;
        }

        private List<CNCSegment> Parse_M14x(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            int reqIndex = 605;
            int setIndex = 606;

            switch (node.Code)
            {
                case 140:
                    reqIndex = 605;
                    setIndex = 606;
                    break;
                case 141:
                    reqIndex = 607;
                    setIndex = 608;
                    break;
                case 142:
                    reqIndex = 609;
                    setIndex = 610;
                    break;
            }

            T9WriteToArray setHeater = new T9WriteToArray(ArrayType.GenData, setIndex, (int)node.Arguments['S']);
            T9WriteToArray heaterRequest = new T9WriteToArray(ArrayType.GenData, reqIndex, 1);
            result.Add(setHeater.GetSegment());
            result.Add(heaterRequest.GetSegment());
            return result;
        }

        private List<CNCSegment> Parse_M19x(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            int reqIndex = 605;
            int setIndex = 606;

            switch (node.Code)
            {
                case 190:
                    reqIndex = 605;
                    setIndex = 606;
                    break;
                case 191:
                    reqIndex = 607;
                    setIndex = 608;
                    break;
                case 192:
                    reqIndex = 609;
                    setIndex = 610;
                    break;
            }

            T9WriteToArray setHeater = new T9WriteToArray(ArrayType.GenData, setIndex, (int)node.Arguments['S']);
            T9WriteToArray heaterRequest = new T9WriteToArray(ArrayType.GenData, reqIndex, 1);
            T12WaitUsingUserArray heaterWait = new T12WaitUsingUserArray(ArrayType.GenData, reqIndex, TriggerType.EqualTo, 0);
            result.Add(setHeater.GetSegment());
            result.Add(heaterRequest.GetSegment());
            result.Add(heaterWait.GetSegment());
            return result;
        }

        /// <summary>
        /// Set Advance Settings as defined in MarlinFW: https://marlinfw.org/docs/gcode/M205.html
        /// M205 [B<µs>] [E<jerk>] [J<deviation>] [S<units/s>] [T<units/s>] [X<jerk>] [Y<jerk>] [Z<jerk>]
        ///         Parameters
        ///         [B<µs>] Minimum segment time(µs)  (Not Implemented)
        /// 
        ///         [E<jumpVelocity>] E max jumpVelocity(units/s)
        /// 
        ///         [J<deviation>]   Junction deviation(requires JUNCTION_DEVIATION) (Not Implemented)
        /// 
        ///         [S<units/s>] Minimum feedrate for print moves(units/s) (Not Implemented)
        /// 
        ///         [T<units/s>]  Minimum feedrate for travel moves(units/s) (Not Implemented)
        /// 
        ///         [X<jumpVelocity>]  X max jumpVelocity(units/s)
        /// 
        ///         [Y<jumpVelocity>] Y max jumpVelocity(units/s)
        /// 
        ///         [Z<jumpVelocity>]  Z max jumpVelocity(units/s)
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        private List<CNCSegment> Parse_M205(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, _conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {

                Axis xAxis = (Axis)toolHead.X;
                Axis yAxis = (Axis)toolHead.Y;
                Axis zAxis = (Axis)toolHead.Z;
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;

                if (_conversionState.CNCParameters.ApplyJumpVelocity)
                {
                    List<AxisMove> auxMoves = new List<AxisMove>();
                    if (node.Arguments.ContainsKey('X'))
                    {
                        auxMoves.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.Arguments['X'] ?? 0) });
                    }
                    if (node.Arguments.ContainsKey('Y'))
                    {
                        auxMoves.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Arguments['Y'] ?? 0) });
                    }
                    if (node.Arguments.ContainsKey('Z'))
                    {
                        auxMoves.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Arguments['Z'] ?? 0) });
                    }
                    if (node.Arguments.ContainsKey('E'))
                    {
                        auxMoves.Add(new AxisMove() { Port = eAxis.PortId, TargetPosition = eAxis.ConvertToCounts(node.Arguments['E'] ?? 0) });
                    }

                    T15SetMaximalVelocityJumpParams maximalVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
                    result.Add(maximalVelocityConfiguration.GetSegment());

                    auxMoves.Clear();
                }
            }

            return result;
        }


        private List<CNCSegment> Parse_M255(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            int reqIndex = 611;
            int setIndex = 612;
            int setPotIndex = 612;
            
            T9WriteToArray setPotFF = new T9WriteToArray(ArrayType.GenData, setPotIndex, (int)(node.Arguments['P'] ?? 0.0));
            T9WriteToArray setFF = new T9WriteToArray(ArrayType.GenData, setIndex, (int)(node.Arguments['S'] ?? 0.0));
            T9WriteToArray FFRequest = new T9WriteToArray(ArrayType.GenData, reqIndex, 1);
            result.Add(setPotFF.GetSegment());
            result.Add(setFF.GetSegment());
            result.Add(FFRequest.GetSegment());
            return result;
        }

        private List<CNCSegment> Parse_M400(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, _conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                Register registerExtTarget = eAxis.CncTarget;
                Register registerMotionMode = eAxis.CncMotionMode;
                Register registerExtSpeed = eAxis.CncSpeed;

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

        private List<CNCSegment> Parse_M420(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {

            double mapNum = node.Arguments['L'].Value;
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray writeToolHeadReg = new T9WriteToArray(ArrayType.GenData, 350, (int)mapNum); // Write flag to start error map swap in routines UP.
            result.Add(writeToolHeadReg.GetSegment());
            T9WriteToArray errMapSwapActive = new T9WriteToArray(ArrayType.GenData, 348, 1); // Set flag for Error map swap active.
            result.Add(errMapSwapActive.GetSegment());
            CNCSegment waitAck = CNCSegmentTypes.Get_T12_WaitUsingArray(ArrayType.GenData, 348, TriggerType.EqualTo, 0); // Create segment to wait for error map flag to set to zero before continuing.
            result.Add(waitAck);
            return result;
        }
        private List<CNCSegment> Parse_M900(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>(); 
            List<AgitoToolhead> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads, _conversionState);

            foreach (AgitoToolhead toolHead in involvedToolHeads)
            {
                AgitoExtruder extruder = (AgitoExtruder)toolHead.Extruder;
                Register kValue = extruder.CncKValue;

                T9WriteToArray setKFactor = new T9WriteToArray(kValue.ArrayType, kValue.Index, (int)(node.Machine.KValue * AuxiliaryConstants.K_VALUE_MULTIPLIER), kValue.PortId);
                result.Add(setKFactor.GetSegment());
            }

            return result;
        }

        private List<CNCSegment> Parse_M605(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            if(node.Arguments.ContainsKey('S'))
            {
                PrintMode mode = (PrintMode)(node.Arguments['S'] ?? 0);
                switch (mode)
                {
                    case PrintMode.SEQUENTIAL_MODE:
                    case PrintMode.COPY_MODE:
                    case PrintMode.INDEPENDENT_MODE:
                    case PrintMode.MIRROR_MODE:
                        _conversionState.PrintMode = mode;
                        break;
                    default:
                        //Ignore command
                        break;
                }
                
            }

            return result;
        }
        
    }
}
