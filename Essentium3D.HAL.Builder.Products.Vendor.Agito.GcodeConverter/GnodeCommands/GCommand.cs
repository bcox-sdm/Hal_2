using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System.Linq;
using System;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;
using Essentium3D.Agito.Domain.Utilities;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands
{
    public class GCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<IToolHeadConvertable> ToolHeads;
        public GCommand(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            _Node = node;
            ToolHeads = toolHeads;
        }

        public List<CNCSegment> Parse()
        {
            switch (_Node.Code)
            {
                case 0:
                case 1:
                    return Parse_G0_1(_Node, ToolHeads);
                case 12:
                    return Parse_G12(_Node, ToolHeads);
                case 27:
                    return Parse_G27(_Node, ToolHeads);
                case 28:
                    return Parse_G28(_Node, ToolHeads);
                case 4:
                    return Parse_G4(_Node);
                case 92:
                    return Parse_G92(_Node, ToolHeads);

            }
            return null;
        }


        private List<CNCSegment> Parse_G4(Gnode.Gnode node)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            int msTime = 0;
            if(node.Arguments.ContainsKey('S') && node.Arguments['S'] != null) //Check Seconds Command
            {
                msTime = (int)node.Arguments['S']*AuxiliaryConstants.SEC_TO_MS;
                
            }
            else
            {
                if(node.Arguments.ContainsKey('P') && (node.Arguments['P'] != null)) // Check miliseconds command
                {
                    msTime = (int)node.Arguments['P'];
                }
            }
            if(msTime > 0)
                result.Add(CNCSegmentTypes.Get_T4_DelaySegment(msTime));
            return result;
        }


        private List<CNCSegment> Parse_G0_1(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            // Local list to collect all commands
            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axis = new List<AxisMove>();
            List<CNCSegment> postCommands = new List<CNCSegment>();

            //For Shared Z Axis
            IAxisConvertable zAxis = toolHeads[0].getZ();
            bool isZadded = false;

            // Get involved Tool Heads depending of Print Mode
            List<IToolHeadConvertable> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads);
            double feedRateFactor = Math.Sqrt(1.0 / involvedToolHeads.Count);

            foreach (IToolHeadConvertable toolHead in involvedToolHeads)
            {
                double[] offsets = toolHead.Offsets;
                IAxisConvertable xAxis = toolHead.getX();
                IAxisConvertable yAxis = toolHead.getY();
                // For Independent Z Axis
                // IAxisConvertable zAxis = zAxis = toolHead.getZ();
                IExtruderConvertable eAxis = toolHead.getExtruder();
                Register registerExtRatio = eAxis.CncRatio;
                Register registerExtTarget = eAxis.CncTarget;
                Register registerMotionMode = eAxis.CncMotionMode;
                Register registerExtSpeed = eAxis.CncSpeed;


                double xPosition = node.X + offsets[0];
                if (node.Arguments.ContainsKey('X'))
                {
                    switch (ConversionState.Instance.PrintMode)
                    {
                        case PrintMode.SEQUENTIAL_MODE:
                            break;
                        case PrintMode.COPY_MODE:
                            xPosition += ConversionState.Instance.CopyModeXOffset[toolHead.getId()];
                            break;
                        case PrintMode.MIRROR_MODE:
                            switch (toolHead.getId())
                            {
                                case 0:
                                    xPosition = ConversionState.Instance.MirrorModeCenter - ConversionState.Instance.MachineParameters.ToolHeadSafeDistance / 2.0 - xPosition;
                                    break;
                                case 1:
                                    xPosition = ConversionState.Instance.MirrorModeCenter + ConversionState.Instance.MachineParameters.ToolHeadSafeDistance / 2.0 + xPosition;
                                    break;
                                default:
                                    break;
                            }
                            break;
                        default:
                            break;
                    }
                      
                    axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(xPosition) });
                }
                if (node.Arguments.ContainsKey('Y'))
                {
                    axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y + offsets[1]) });
                }

                if (node.Arguments.ContainsKey('Z'))  //Assuming we only have Z only motions
                {
                    SetERatio(result, registerExtRatio, 0, toolHead.getId());
                    if (!isZadded)
                    {   
                        // local function for unit conversion
                        int verticalVectorUnitsToCounts(double x) => zAxis.ConvertToCounts(x);

                        // Add Vertical Vector Params if needed
                        if (!ConversionState.Instance.IsLastZMotion) //Check if first Z Motion
                        {
                            postCommands.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                           verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalAcceleration),
                                                                           verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalDeceleration),
                                                                           (JerkType)(ConversionState.Instance.CNCParameters.VerticalJerk)));
                        }

                        // Add Z Motion
                        int feedRate = verticalVectorUnitsToCounts(node.Machine.Feedrate);
                        postCommands.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { zAxis.PortId }, new int[] { verticalVectorUnitsToCounts(node.Z + offsets[2]) }, feedRate, endSpeed: 0));
                        ConversionState.Instance.IsLastZMotion = true;
                        isZadded = true;
                    }
                }

                if (node.Arguments.ContainsKey('E'))
                {
                    if (node.IsOnlyEMove)  //Only E motion || node.IsOnlyEMove
                    {
                        // local function for unit conversion
                        int extruderUnitsToCounts(double x) => eAxis.ConvertToCounts(x);

                        // Add Motion Command
                        int feedRate = extruderUnitsToCounts(node.Machine.Feedrate);
                        int distance = extruderUnitsToCounts(node.E_delta);  // [um] 
                        if (distance == 0)
                            distance = 1;
                        CNCSegment eOnlyMotion = CNCSegmentTypes.Get_T17_MultipleWriteToArray(
                                    registerExtTarget.ArrayType,
                                    registerExtTarget.Index,
                                    new int[] { distance, feedRate, 1, (int)ExtruderMotionModeType.PTP },
                                    cncAxisId: registerExtTarget.PortId);

                        SetERatio(result, registerExtRatio, 0, toolHead.getId());
                        result.Add(eOnlyMotion);

                        if (!node.Arguments.ContainsKey('S'))
                        {
                            // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                            CNCSegment waitExtruder = CNCSegmentTypes.Get_T12_WaitUsingArray(registerExtTarget.ArrayType,
                                        registerMotionMode.Index,
                                        TriggerType.EqualTo,
                                        (int)ExtruderMotionModeType.STANDBY,
                                        cncAxisId: registerExtTarget.PortId);
                            postCommands.Add(waitExtruder);

                        }
                    }
                    else
                    {
                        
                        double eRatio = node.ERatio * feedRateFactor;
                        SetERatio(result, registerExtRatio, (int)(eRatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * xAxis.UserUnits.UnitsPerCountRatio * eAxis.UserUnits.CountsPerUnitRatio), toolHead.getId());
                    }
                }
                else
                {
                    SetERatio(result, registerExtRatio, 0, toolHead.getId());
                }

            }

            // Add post commands (Z Motion, E only motion waits, others)
            result.AddRange(postCommands);

            // Add Path Vector Parameters and combine all axis motions in a single Linear Motion Command
            if (axis.Count > 0)
            {

                //For XY Vector Parameters Conversions
                int pathVectorUnitsToCounts(double x) => toolHeads[0].getX().ConvertToCounts(x);

                if (ConversionState.Instance.IsLastZMotion) //Check if last is Z Motion
                {
                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathAcceleration),
                                                                    pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathDeceleration),
                                                                    (JerkType)(ConversionState.Instance.CNCParameters.PathJerk)));

                    ConversionState.Instance.IsLastZMotion = false;
                }
                int feedRate = pathVectorUnitsToCounts(node.Machine.Feedrate / feedRateFactor);
                T1LinearMove newSegment = new T1LinearMove(axis, feedRate, feedRate);

                result.Add(newSegment.GetSegment());
            }

            return result;
        }

        /// <summary>
        /// Cleaning Routine: 
        /// G12: Both heads perform cleaning routine
        /// G12 T[0-9]: Selected T[0-9] performs cleaning routine
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        private List<CNCSegment> Parse_G12(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            if (ConversionState.Instance.IsLastZMotion) //Check if last is Z Motion
            {
                //Recover Path Vector Parameters
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                toolHeads[0].getX().ConvertToCounts(ConversionState.Instance.CNCParameters.PathAcceleration),
                                                                toolHeads[0].getX().ConvertToCounts(ConversionState.Instance.CNCParameters.PathDeceleration),
                                                                (JerkType)(ConversionState.Instance.CNCParameters.PathJerk)));

                ConversionState.Instance.IsLastZMotion = false;
            }

            if (node.Arguments.ContainsKey('T')) // Specific head is selected
            {
                IToolHeadConvertable toolHead = toolHeads[(int)node.Arguments['T']];
                
                IAxisConvertable xAxis = toolHead.getX();
                IAxisConvertable yAxis = toolHead.getY();

                WipeParameters wp = GetWipeParameters(node, toolHead);

                IExtruderConvertable eAxis = toolHead.getExtruder();
                Register registerExtRatio = eAxis.CncRatio;
                SetERatio(result, registerExtRatio, 0, toolHead.getId());

                foreach (double[] move in wp.wipeMoves)
                {

                    List<AxisMove> axisMotions = new List<AxisMove>();
                    axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wp.wipePosition[0] + move[0] ) });
                    axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wp.wipePosition[1] + move[1] ) });
                    T1LinearMove newSegment = new T1LinearMove(axisMotions, xAxis.ConvertToCounts(wp.wipeFeedrate) , xAxis.ConvertToCounts(wp.wipeFeedrate));
                    result.Add(newSegment.GetSegment());
                }
            }
            else // All Heads move
            {
                List<IToolHeadConvertable> tools = (from toolhead in toolHeads
                                                    select toolhead as IToolHeadConvertable).ToList();

                WipeParameters wp_test = GetWipeParameters(node, tools[0]);
                double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / tools.Count);
                int wipeFeedrateCounts = tools[0].getX().ConvertToCounts(wp_test.wipeFeedrate* feedrateMultiplier);

                for (int i = 0; i < tools[0].WipeMoves[WipeOptions.Blade].Count; ++i)
                {
                    List<AxisMove> axisMotions = new List<AxisMove>();

                    foreach (IToolHeadConvertable toolHead in tools)
                    {
                        WipeParameters wp = GetWipeParameters(node, toolHead);

                        IExtruderConvertable eAxis = toolHead.getExtruder();
                        Register registerExtRatio = eAxis.CncRatio;
                        SetERatio(result, registerExtRatio, 0, toolHead.getId());
                        IAxisConvertable xAxis = toolHead.getX();
                        IAxisConvertable yAxis = toolHead.getY();

                        double[] wipePosition = wp.wipePosition;
                        double[] wipeMove = wp.wipeMoves[i];

                        axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wipePosition[0] + wipeMove[0]) });
                        axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wipePosition[1] + wipeMove[1]) });
                    }

                    T1LinearMove newSegment = new T1LinearMove(axisMotions, wipeFeedrateCounts, wipeFeedrateCounts);
                    result.Add(newSegment.GetSegment());
                }
            }
            if(result.Count > 0)
            {
                result.Last().EndVelocity = 0;
            }

            return result;
        }

        class WipeParameters
        {
            public double[] wipePosition;
            public double wipeFeedrate;
            public List<double[]> wipeMoves;
        }
        private WipeParameters GetWipeParameters(Gnode.Gnode node, IToolHeadConvertable toolHead)
        {
            WipeParameters wp = new WipeParameters();

            if (node.Arguments.ContainsKey('S'))
            {
                switch ((int)node.Arguments['S'])
                {
                    case 0:
                        wp.wipePosition = toolHead.WipePosition[WipeOptions.Blade];
                        wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Blade];
                        wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Blade];
                        break;
                    case 1:
                        wp.wipePosition = toolHead.WipePosition[WipeOptions.Brush];
                        wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Brush];
                        wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Brush];
                        break;
                    case 2:
                        wp.wipePosition = toolHead.WipePosition[WipeOptions.Both];
                        wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Both];
                        wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Both];
                        break;
                    default:
                        wp.wipePosition = toolHead.WipePosition[WipeOptions.Blade];
                        wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Blade];
                        wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Blade];
                        break;
                }
            }
            else
            {
                // Same as default which should be same as P0
                wp.wipePosition = toolHead.WipePosition[WipeOptions.Blade];
                wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Blade];
                wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Blade];
            }
            
            return wp;
        }
        /// <summary>
        /// Park the nozzle at a predefined XYZ position
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        private List<CNCSegment> Parse_G27(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {

            List<CNCSegment> result = new List<CNCSegment>();
            foreach (IToolHeadConvertable toolHead in toolHeads)
            {

                IExtruderConvertable eAxis = toolHead.getExtruder();
                Register registerExtRatio = eAxis.CncRatio;
                SetERatio(result, registerExtRatio, 0, toolHead.getId());
            }

            IAxisConvertable zAxis = toolHeads[0].getZ();

            if (node.Arguments.ContainsKey('P'))
            {
                int zAction = (int)node.Arguments['P'];
                switch (zAction)
                {
                    case 0:
                        _G27_P0(node, toolHeads, zAxis, result);
                        break;
                    case 1:
                        break; 
                    case 2:
                        _G27_P2(node, toolHeads, zAxis, result);
                        break;
                    default:
                        _G27_P2(node, toolHeads, zAxis, result);
                        break;
                }

            }
            else
                _G27_P2(node, toolHeads, zAxis, result);


            int pathVectorUnitsToCounts(double x) => toolHeads[0].getX().ConvertToCounts(x);
            if (ConversionState.Instance.IsLastZMotion) //Check if last is Z Motion
            {
                //Recover Path Vector Parameters
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                                pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathAcceleration),
                                                                pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathDeceleration),
                                                                (JerkType)(ConversionState.Instance.CNCParameters.PathJerk)));

                ConversionState.Instance.IsLastZMotion = false;
            }

            _G27_XY_Move(node, toolHeads, result);

            return result;

        }
        private ParkOptions ParkOptions_Scode(Gnode.Gnode node)
        {
            ParkOptions prkOptions = ParkOptions.G27_M125;      // Default park option
            if (node.Arguments.ContainsKey('S'))                // Select park option from configs based on Scode
            {
                int parkAction = (int)node.Arguments['S'];
                switch (parkAction)
                {
                    case 1:
                        prkOptions = ParkOptions.G27_M125;
                        break;
                    case 2:
                        prkOptions = ParkOptions.Purge;
                        break;
                    case 3:
                        prkOptions = ParkOptions.Door;
                        break;
                    case 4:
                        prkOptions = ParkOptions.Bellows;
                        break;
                }
            }

            return prkOptions;
        }
        private void _G27_XY_Move(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads, List<CNCSegment> result)
        {
            ParkOptions prkOptions = ParkOptions_Scode(node);

            if (node.Arguments.ContainsKey('T')) // Specific head is selected
            {
                IToolHeadConvertable toolHead = toolHeads[(int)node.Arguments['T']];

                IAxisConvertable xAxis = toolHead.getX();
                IAxisConvertable yAxis = toolHead.getY();
                int feedrate = xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.XYSpeed]);

                List<AxisMove> axisMotions = new List<AxisMove>();
                axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.X]) });
                axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.Y]) });
                T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);
                result.Add(newSegment.GetSegment());
            }
            else // All Heads move
            {
                List<IToolHeadConvertable> tools = (from toolhead in toolHeads
                                                    select toolhead as IToolHeadConvertable).ToList();

                double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / tools.Count);
                double parkSpeed = tools[0].ParkParameters[prkOptions][(int)ParkArgs.XYSpeed];
                int feedrate = tools[0].getX().ConvertToCounts(parkSpeed * feedrateMultiplier);

                List<AxisMove> axisMotions = new List<AxisMove>();

                foreach (IToolHeadConvertable toolHead in tools)
                {
                    IAxisConvertable xAxis = toolHead.getX();
                    IAxisConvertable yAxis = toolHead.getY();

                    axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition =  xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.X]) });
                    axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.Y]) });
                }

                T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);
                result.Add(newSegment.GetSegment());
            }
        }

        void _G27_P0(Gnode.Gnode gnode, List<IToolHeadConvertable> ths, IAxisConvertable z, List<CNCSegment> results)
        {
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);
            if (ConversionState.Instance.LastPosition[(int)z.PortId] > verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]))
                return;

            // Add Vertical Vector Params if needed
            if (!ConversionState.Instance.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalDeceleration),
                                                               (JerkType)(ConversionState.Instance.CNCParameters.VerticalJerk)));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            double newZPosition = ths[0].G27_P0_1_Z;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { verticalVectorUnitsToCounts(newZPosition) },
                feedRate, endSpeed: 0));
            ConversionState.Instance.IsLastZMotion = true;
        }

        void _G27_P1(Gnode.Gnode gnode, List<IToolHeadConvertable> ths, IAxisConvertable z, List<CNCSegment> results)
        {
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

            // Add Vertical Vector Params if needed
            if (!ConversionState.Instance.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalDeceleration),
                                                               (JerkType)(ConversionState.Instance.CNCParameters.VerticalJerk)));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            double newZPosition = ths[0].G27_P0_1_Z;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { verticalVectorUnitsToCounts(newZPosition) },
                feedRate, endSpeed: 0));
            ConversionState.Instance.IsLastZMotion = true;
        }

        void _G27_P2(Gnode.Gnode gnode, List<IToolHeadConvertable> ths, IAxisConvertable z, List<CNCSegment> results)
        {
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

            // Add Vertical Vector Params if needed
            if (!ConversionState.Instance.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(ConversionState.Instance.CNCParameters.VerticalDeceleration),
                                                               (JerkType)(ConversionState.Instance.CNCParameters.VerticalJerk)));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            int newZPositionCnts = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]) + ConversionState.Instance.LastPosition[(int)z.PortId];
            newZPositionCnts = newZPositionCnts > verticalVectorUnitsToCounts(ConversionState.Instance.MachineParameters.ZMaxLimit) ?
                verticalVectorUnitsToCounts(ConversionState.Instance.MachineParameters.ZMaxLimit) : newZPositionCnts;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { newZPositionCnts },
                feedRate, endSpeed: 0));
            ConversionState.Instance.IsLastZMotion = true;
        }

        private List<CNCSegment> Parse_G28(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            // Local list to buffer motions
            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axisMotions = new List<AxisMove>();

            // Get involved Tool Heads depending of Print Mode
            List<IToolHeadConvertable> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads);

            // Buffer Motions
            foreach (IToolHeadConvertable toolHead in involvedToolHeads)
            {
                double[] offsets = toolHead.Offsets;
                IAxisConvertable xAxis = toolHead.getX();
                IAxisConvertable yAxis = toolHead.getY();
                IAxisConvertable zAxis = toolHead.getZ();
                IExtruderConvertable eAxis = toolHead.getExtruder();

                axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(xAxis.HomePosition) });
                axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(yAxis.HomePosition) });

                SetERatio(result, eAxis.CncRatio, 0, toolHead.getId());
            }

            
            int pathVectorUnitsToCounts(double x) => toolHeads[0].getX().ConvertToCounts(x);

            //Set Path Vector Parameters
            result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(ConversionState.Instance.CNCParameters.AgitoInternalFeedRateOverride,
                                                            pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathAcceleration),
                                                            pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.PathDeceleration),
                                                            (JerkType)(ConversionState.Instance.CNCParameters.PathJerk)));

            // Combine buffered motions into single Linear Motion Command

            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / involvedToolHeads.Count);
            int feedRate = pathVectorUnitsToCounts(ConversionState.Instance.CNCParameters.HomingXYSpeed * feedrateMultiplier);
            T1LinearMove newSegment = new T1LinearMove(axisMotions, feedRate, 0);
            result.Add(newSegment.GetSegment());

            // Update Conversion State
            ConversionState.Instance.IsLastZMotion = false;
            return result;
        }

        /// <summary>
        /// Handles E ratio on Segments and internal ConversionState
        /// </summary>
        /// <param name="result"></param>
        /// <param name="registerExtRatio"></param>
        /// <param name="eRatio"></param>
        /// <param name="toolHeadId"></param>
        private void SetERatio(List<CNCSegment> result, Register registerExtRatio, int eRatio, int toolHeadId)
        {
            if (ConversionState.Instance.LastEratio[toolHeadId] != eRatio) //Check if E ratio is different from 0
            {
                result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       eRatio,
                       registerExtRatio.PortId));

            }
            ConversionState.Instance.LastEratio[toolHeadId] = eRatio;
        }


        private List<CNCSegment> Parse_G92(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axis = new List<AxisMove>();
            List<CNCSegment> postCommands = new List<CNCSegment>();

            bool isZadded = false;

            // Get involved Tool Heads depending of Print Mode
            List<IToolHeadConvertable> involvedToolHeads = Utilities.GetInvolvedToolHeads(node, toolHeads);

            // Buffer Motions
            foreach (IToolHeadConvertable toolHead in involvedToolHeads)
            {

                IAxisConvertable xAxis = toolHead.getX();
                IAxisConvertable yAxis = toolHead.getY();
                IAxisConvertable zAxis = toolHead.getZ();
                IExtruderConvertable eAxis = toolHead.getExtruder();
                Register registerExtRatio = eAxis.CncRatio;
                Register registerExtTarget = eAxis.CncTarget;
                Register registerMotionMode = eAxis.CncMotionMode;
                Register registerExtSpeed = eAxis.CncSpeed;

                if (node.Arguments.ContainsKey('X'))
                {
                    double xOffset = ConversionState.Instance.PrintMode == PrintMode.COPY_MODE ? ConversionState.Instance.CopyModeXOffset[toolHead.getId()] : 0;
                    axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X + xOffset) });
                }
                if (node.Arguments.ContainsKey('Y'))
                {
                    axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y) });
                }
                if (node.Arguments.ContainsKey('Z'))
                {
                    if(isZadded)
                        axis.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z) });
                }
                if (node.Arguments.ContainsKey('E'))
                {
                    int targetPosition = eAxis.ConvertToCounts(node.E);

                    CNCSegment writePosition = CNCSegmentTypes.Get_T9_WriteToUserArray(registerExtTarget.ArrayType, registerExtTarget.Index, targetPosition, registerExtTarget.PortId);
                    CNCSegment writeSetMode = CNCSegmentTypes.Get_T9_WriteToUserArray(registerMotionMode.ArrayType, registerMotionMode.Index, (int)ExtruderMotionModeType.SET_POSITION, registerMotionMode.PortId);
                    result.Add(writePosition);
                    result.Add(writeSetMode);

                    // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                    CNCSegment waitExtruder = CNCSegmentTypes.Get_T12_WaitUsingArray(registerExtTarget.ArrayType,
                                registerMotionMode.Index,
                                TriggerType.EqualTo,
                                (int)ExtruderMotionModeType.STANDBY,
                                cncAxisId: registerExtTarget.PortId);
                    postCommands.Add(waitExtruder);
                }
            }

            // Add post commands (E only motion waits, others)
            result.AddRange(postCommands);

            if (axis.Count > 0)
            {
                T13SetPositions newSegment = new T13SetPositions(axis);
                result.Add(newSegment.GetSegment());
            }
            return result;
        }
    }
}
