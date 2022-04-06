using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Settings;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public class Gcode1_240 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var conversionState240 = conversionState as ConversionState240;

            // Local list to collect all commands
            var result = new List<CNCSegment>();
            var axis = new List<AxisMove>();
            var postCommands = new List<CNCSegment>();
            var gCodeUtilites = new GCodeUtilities();

            //For Shared Z Axis
            var zAxis = (Axis)toolHeads[0].Z;
            var isZadded = false;

            // Get involved Tool Heads depending of Print Mode
            var involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, conversionState240);
            var feedRateFactor = Math.Sqrt(1.0 / involvedToolHeads.Count);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                var offsets = toolHead.Offsets;
                var xAxis = toolHead._x;
                var yAxis = toolHead._y;

                // For Independent Z Axis
                // Axis zAxis = zAxis = toolHead.Z;
                var eAxis = (AgitoExtruder)toolHead.Extruder;
                var registerExtRatio = eAxis.CncRatio;
                var registerExtTarget = eAxis.CncTarget;
                var registerMotionMode = eAxis.CncMotionMode;
                var registerExtSpeed = eAxis.CncSpeed;
                var xPosition = node.X + offsets[0];

                if (node.Arguments.ContainsKey('X'))
                {
                    throw new Exception($@"JJF -- Need 240 logic here.");

                    switch (conversionState240.PrintMode)
                    {
                        case PrintMode.SEQUENTIAL_MODE:
                            break;
                        case PrintMode.COPY_MODE:
                            //xPosition += conversionState240.CopyModeXOffset[(int)toolHead.ID];
                            break;
                        case PrintMode.MIRROR_MODE:
                            switch (toolHead.ID)
                            {
                                case HSE_ToolHeadID.T0:
                                    //xPosition = conversionState240.MirrorModeCenter - conversionState240.CNCParameters.ToolHeadSafeDistance / 2.0 - xPosition;
                                    break;
                                case HSE_ToolHeadID.T1:
                                    //xPosition = conversionState240.MirrorModeCenter + conversionState240.CNCParameters.ToolHeadSafeDistance / 2.0 + xPosition;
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
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState240);

                    if (!isZadded)
                    {
                        // local function for unit conversion
                        int verticalVectorUnitsToCounts(double x) => zAxis.ConvertToCounts(x);

                        // Add Vertical Vector Params if needed
                        if (!conversionState240.IsLastZMotion) //Check if first Z Motion
                        {
                            postCommands.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState240.CNCParameters.AgitoInternalFeedRateOverride,
                                                                           verticalVectorUnitsToCounts(conversionState240.CNCParameters.VerticalAcceleration),
                                                                           verticalVectorUnitsToCounts(conversionState240.CNCParameters.VerticalDeceleration),
                                                                           (JerkType)conversionState240.CNCParameters.VerticalJerk));
                        }

                        // Add Z Motion
                        int feedRate = verticalVectorUnitsToCounts(node.Machine.Feedrate);
                        postCommands.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { zAxis.PortId }, new int[] { verticalVectorUnitsToCounts(node.Z + offsets[2]) }, feedRate, endSpeed: 0));
                        conversionState240.IsLastZMotion = true;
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

                        gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState240);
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
                        gCodeUtilites.SetERatio(result, registerExtRatio, (int)(eRatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * xAxis.UserUnits.UnitsPerCountRatio * eAxis.UserUnits.CountsPerUnitRatio), (int)toolHead.ID, conversionState240);
                    }
                }
                else
                {
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState240);
                }

            }

            // Add post commands (Z Motion, E only motion waits, others)
            result.AddRange(postCommands);

            // Add Path Vector Parameters and combine all axis motions in a single Linear Motion Command
            if (axis.Count > 0)
            {

                //For XY Vector Parameters Conversions
                int pathVectorUnitsToCounts(double x) => toolHeads[0]._x.ConvertToCounts(x);

                if (conversionState.IsLastZMotion) //Check if last is Z Motion
                {
                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    pathVectorUnitsToCounts(conversionState.CNCParameters.PathAcceleration),
                                                                    pathVectorUnitsToCounts(conversionState.CNCParameters.PathDeceleration),
                                                                    (JerkType)conversionState.CNCParameters.PathJerk));

                    conversionState.IsLastZMotion = false;
                }
                int feedRate = pathVectorUnitsToCounts(node.Machine.Feedrate / feedRateFactor);
                T1LinearMove newSegment = new T1LinearMove(axis, feedRate, feedRate);

                result.Add(newSegment.GetSegment());
            }

            return result;
        }
    }

    public class Gcode1_280 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var conversionState280 = conversionState as ConversionState280;

            // Local list to collect all commands
            var result = new List<CNCSegment>();
            var axis = new List<AxisMove>();
            var postCommands = new List<CNCSegment>();
            var gCodeUtilites = new GCodeUtilities();

            //For Shared Z Axis
            var zAxis = (Axis)toolHeads[0].Z;
            var isZadded = false;

            // Get involved Tool Heads depending of Print Mode
            var involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, conversionState280);
            var feedRateFactor = Math.Sqrt(1.0 / involvedToolHeads.Count);

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                var offsets = toolHead.Offsets;
                var xAxis = toolHead._x;
                var yAxis = toolHead._y;

                // For Independent Z Axis
                // Axis zAxis = zAxis = toolHead.Z;
                var eAxis = (AgitoExtruder)toolHead.Extruder;
                var registerExtRatio = eAxis.CncRatio;
                var registerExtTarget = eAxis.CncTarget;
                var registerMotionMode = eAxis.CncMotionMode;
                var registerExtSpeed = eAxis.CncSpeed;
                var xPosition = node.X + offsets[0];

                if (node.Arguments.ContainsKey('X'))
                {
                    switch (conversionState280.PrintMode)
                    {
                        case PrintMode.SEQUENTIAL_MODE:
                            break;
                        case PrintMode.COPY_MODE:
                            xPosition += conversionState280.CopyModeXOffset[(int)toolHead.ID];
                            break;
                        case PrintMode.MIRROR_MODE:
                            switch (toolHead.ID)
                            {
                                case HSE_ToolHeadID.T0:
                                    xPosition = conversionState280.MirrorModeCenter - (conversionState280.CNCParameters as CncSettings280).ToolHeadSafeDistance / 2.0 - xPosition;
                                    break;
                                case HSE_ToolHeadID.T1:
                                    xPosition = conversionState280.MirrorModeCenter + (conversionState280.CNCParameters as CncSettings280).ToolHeadSafeDistance / 2.0 + xPosition;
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
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState280);
                    if (!isZadded)
                    {
                        // local function for unit conversion
                        int verticalVectorUnitsToCounts(double x) => zAxis.ConvertToCounts(x);

                        // Add Vertical Vector Params if needed
                        if (!conversionState280.IsLastZMotion) //Check if first Z Motion
                        {
                            postCommands.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState280.CNCParameters.AgitoInternalFeedRateOverride,
                                                                           verticalVectorUnitsToCounts(conversionState280.CNCParameters.VerticalAcceleration),
                                                                           verticalVectorUnitsToCounts(conversionState280.CNCParameters.VerticalDeceleration),
                                                                           (JerkType)conversionState280.CNCParameters.VerticalJerk));
                        }

                        // Add Z Motion
                        int feedRate = verticalVectorUnitsToCounts(node.Machine.Feedrate);
                        postCommands.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { zAxis.PortId }, new int[] { verticalVectorUnitsToCounts(node.Z + offsets[2]) }, feedRate, endSpeed: 0));
                        conversionState.IsLastZMotion = true;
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

                        gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState280);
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
                        gCodeUtilites.SetERatio(result, registerExtRatio, (int)(eRatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * xAxis.UserUnits.UnitsPerCountRatio * eAxis.UserUnits.CountsPerUnitRatio), (int)toolHead.ID, conversionState280);
                    }
                }
                else
                {
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState280);
                }

            }

            // Add post commands (Z Motion, E only motion waits, others)
            result.AddRange(postCommands);

            // Add Path Vector Parameters and combine all axis motions in a single Linear Motion Command
            if (axis.Count > 0)
            {

                //For XY Vector Parameters Conversions
                int pathVectorUnitsToCounts(double x) => toolHeads[0]._x.ConvertToCounts(x);

                if (conversionState.IsLastZMotion) //Check if last is Z Motion
                {
                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    pathVectorUnitsToCounts(conversionState.CNCParameters.PathAcceleration),
                                                                    pathVectorUnitsToCounts(conversionState.CNCParameters.PathDeceleration),
                                                                    (JerkType)conversionState.CNCParameters.PathJerk));

                    conversionState.IsLastZMotion = false;
                }
                int feedRate = pathVectorUnitsToCounts(node.Machine.Feedrate / feedRateFactor);
                T1LinearMove newSegment = new T1LinearMove(axis, feedRate, feedRate);

                result.Add(newSegment.GetSegment());
            }

            return result;

        }
    }
}
