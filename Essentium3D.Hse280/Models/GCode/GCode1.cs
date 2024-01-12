using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using Essentium3D.Hse280.Settings;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse280.Models
{

    public class GCode1 : GcodeBase
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState)
        {
            var toolHeads = conversionState.ToolHeads;
            // I think this will come out as null on runtime. 
            var conversionState280 = conversionState as Hse280ConversionState;

            // Local list to collect all commands
            var result = new List<CNCSegment>();
            var axis = new List<AxisMove>();
            var postCommands = new List<CNCSegment>();
            

            //For Shared Z Axis
            var zAxis = (Axis)toolHeads[0].Z;
            var isZadded = false;

            // Get involved Tool Heads depending of Print Mode
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);

            var feedRateFactor = Math.Sqrt(1.0 / involvedToolHeads.Count);

            // Buffer Motions
            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                var offsets = toolHead.Offsets;
                var xAxis = toolHead.X;
                var yAxis = toolHead.Y;
                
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
                        case PrintModeHse.SEQUENTIAL_MODE:
                            break;
                        case PrintModeHse.COPY_MODE:
                            xPosition += conversionState280.CopyModeXOffset[(int)toolHead.ID];
                            break;
                        case PrintModeHse.MIRROR_MODE:
                            switch (toolHead.ID)
                            {
                                case 0:
                                    xPosition = conversionState280.MirrorModeCenter - (conversionState280.CNCParameters as CncSettings).ToolHeadSafeDistance / 2.0 - xPosition;
                                    break;
                                case 1:
                                    xPosition = conversionState280.MirrorModeCenter + (conversionState280.CNCParameters as CncSettings).ToolHeadSafeDistance / 2.0 + xPosition;
                                    break;
                                default:
                                    break;
                            }
                            break;
                        default:
                            break;
                    }

                    axis.Add(new AxisMove() { Port = (xAxis as AgitoMainAxis).PortId, TargetPosition = xAxis.ConvertToCounts(xPosition) });
                }
                if (node.Arguments.ContainsKey('Y'))
                {
                    axis.Add(new AxisMove() { Port = (yAxis as AgitoMainAxis).PortId, TargetPosition = yAxis.ConvertToCounts(node.Y + offsets[1]) });
                }

                if (node.Arguments.ContainsKey('Z'))  //Assuming we only have Z only motions
                {
                    conversionState.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID);
                    if (!isZadded)
                    {
                        // local function for unit conversion
                        int verticalVectorUnitsToCounts(double x) => zAxis.ConvertToCounts(x);

                        // Add Vertical Vector Params if needed
                        if (!conversionState280.IsLastVerticalMotion) //Check if first Z Motion
                        {
                            postCommands.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState280.CNCParameters.AgitoInternalFeedRateOverride,
                                                                           verticalVectorUnitsToCounts(conversionState280.CNCParameters.VerticalAcceleration),
                                                                           verticalVectorUnitsToCounts(conversionState280.CNCParameters.VerticalDeceleration),
                                                                           (JerkType)conversionState280.CNCParameters.VerticalJerk));
                        }

                        // Add Z Motion
                        int feedRate = verticalVectorUnitsToCounts(node.Machine.Feedrate);
                        postCommands.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { zAxis.PortId }, new int[] { verticalVectorUnitsToCounts(node.Z + offsets[2]) }, feedRate, endSpeed: 0)); // Adds the Z offset to the Z command per hozzle. 
                        conversionState.IsLastVerticalMotion = true;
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

                        conversionState.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID);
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
                        conversionState.SetERatio(result, registerExtRatio, (int)(eRatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * (xAxis as AgitoMainAxis).UserUnits.UnitsPerCountRatio * eAxis.UserUnits.CountsPerUnitRatio), (int)toolHead.ID);
                    }
                }
                else
                {
                    conversionState.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID);
                }

            }

            // Add post commands (Z Motion, E only motion waits, others)
            result.AddRange(postCommands);

            // Add Path Vector Parameters and combine all axis motions in a single Linear Motion Command
            if (axis.Count > 0)
            {

                //For XY Vector Parameters Conversions
                int pathVectorUnitsToCounts(double x) => toolHeads[0].X.ConvertToCounts(x);

                if (conversionState.IsLastVerticalMotion) //Check if last is Z Motion
                {
                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    pathVectorUnitsToCounts(conversionState.CNCParameters.PathAcceleration),
                                                                    pathVectorUnitsToCounts(conversionState.CNCParameters.PathDeceleration),
                                                                    (JerkType)conversionState.CNCParameters.PathJerk));

                    conversionState.IsLastVerticalMotion = false;
                }
                int feedRate = pathVectorUnitsToCounts(node.Machine.Feedrate / feedRateFactor);
                T1LinearMove newSegment = new T1LinearMove(axis, feedRate, feedRate);

                result.Add(newSegment.GetSegment());
            }

            return result;

        }
    }
}
