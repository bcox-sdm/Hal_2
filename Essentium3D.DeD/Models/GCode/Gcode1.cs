using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.DeD.Models
{
    public class Gcode1 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            //var conversionState240 = conversionState  as conversionState240;

            // Local list to collect all commands
            var result = new List<CNCSegment>();
            var axis = new List<AxisMove>();
            var postCommands = new List<CNCSegment>();
            var gCodeUtilites = new GCodeUtilities();

            //For Shared Z Axis
            var zAxis = (Axis)toolHeads[0].Z;
            var isZadded = false;

            //check if no motion, in case of commanded motion to current point
            if(node.Length == 0 && node.E_delta ==0)
            {
                return result;
            }
            
            // Get involved Tool Heads depending of Print Mode
            var involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, conversionState);
            var feedRateFactor = Math.Sqrt(1.0 / involvedToolHeads.Count);

            // Precalculate feedrate
            int XYVectorUnitsToCounts(double x) => toolHeads[0].X.ConvertToCounts(x);
            int ZVectorUnitsToCounts(double x) => toolHeads[0].Z.ConvertToCounts(x);

            var unitVector = node.UnitVector;

            double[] projectedVels = new double[] { node.Machine.Feedrate*unitVector.X,
                                                            node.Machine.Feedrate*unitVector.Y,
                                                            node.Machine.Feedrate*unitVector.Z };

            double[] projectedVelInCounts = new double[]
            {
                    XYVectorUnitsToCounts(projectedVels[0]),
                    XYVectorUnitsToCounts(projectedVels[1]),
                    ZVectorUnitsToCounts(projectedVels[2]),
            };

            // Check that Max velocities are not exceeded
            double maxZVelInCounts = ZVectorUnitsToCounts(conversionState.CNCParameters.VerticalMaxVelocity);
            double maxPathVelocity = XYVectorUnitsToCounts(conversionState.CNCParameters.PathMaxVelocity);
            projectedVelInCounts[2] = Math.Min(Math.Abs(projectedVelInCounts[2]), maxZVelInCounts);

            double s = 0;
            for (int i = 0; i < projectedVelInCounts.Count(); i++)
            {
                s += Math.Pow(projectedVelInCounts[i], 2);
            }

            int feedRateInCounts = (int)Math.Sqrt(s); // vector counts/s
            var vectorUnitsPerCount = node.Machine.Feedrate / feedRateInCounts; // mm/s / counts/s

            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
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

                if (node.Arguments.ContainsKey('X'))
                {
                    axis.Add(new AxisMove() { Port = (xAxis as AgitoMainAxis).PortId, TargetPosition = xAxis.ConvertToCounts(node.X + offsets[0]) });
                }
                if (node.Arguments.ContainsKey('Y'))
                {
                    axis.Add(new AxisMove() { Port = (yAxis as AgitoMainAxis).PortId, TargetPosition = yAxis.ConvertToCounts(node.Y + offsets[1]) });
                }

                if (node.Arguments.ContainsKey('Z'))
                {
                    if (node.IsOnlyZMove)
                    {
                        //!!!!!!!! This commented-out code only applies to DED.  Commenting out for testing only.  Must implement a different way in the end 

                        //gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState);

                        //if (!isZadded)
                        //{
                        //    // local function for unit conversion
                        //    int verticalVectorUnitsToCounts(double x) => zAxis.ConvertToCounts(x);

                        //    // Add Vertical Vector Params if needed
                        //    if (!conversionState.IsLastZMotion) //Check if first Z Motion
                        //    {
                        //        postCommands.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                        //                                                       verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalAcceleration),
                        //                                                       verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalDeceleration),
                        //                                                       (JerkType)conversionState.CNCParameters.VerticalJerk));
                        //    }

                        //    // Add Z Motion
                        //    int feedRate = verticalVectorUnitsToCounts(node.Machine.Feedrate);
                        //    postCommands.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { zAxis.PortId }, new int[] { verticalVectorUnitsToCounts(node.Z + offsets[2]) }, feedRate, endSpeed: 0)); // Adds the Z offset to the Z command per hozzle. 
                        //    conversionState.IsLastZMotion = true;
                        //    isZadded = true;
                        //}
                    }
                    else // Is 3D Move
                    {
                        if (!isZadded)
                        {
                            axis.Add(new AxisMove() { Port = (zAxis as AgitoMainAxis).PortId, TargetPosition = zAxis.ConvertToCounts(node.Z + offsets[2]) });
                            isZadded = true;
                        }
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

                        gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState);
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

                        gCodeUtilites.SetERatio(result, registerExtRatio, (int)(eRatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * vectorUnitsPerCount * eAxis.UserUnits.CountsPerUnitRatio), (int)toolHead.ID, conversionState);
                    }
                }
                else
                {
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState);
                }

            }

            // Add post commands (Z Only Motion, E only motion waits, others)
            result.AddRange(postCommands);

            // Add Path Vector Parameters and combine all axis motions in a single Linear Motion Command
            if (axis.Count > 0)
            {
                //For  Vector Parameters Conversions

                if (conversionState.IsLastZMotion) //Check if last is Z Motion
                {
                    var accel = XYVectorUnitsToCounts(conversionState.CNCParameters.PathAcceleration);
                    var decel = XYVectorUnitsToCounts(conversionState.CNCParameters.PathDeceleration);

                    // Check if Vase Mode and protect of High Accels
                    if (axis.Any(x => x.Port == zAxis.PortId))
                    {
                        var maxZAccel = ZVectorUnitsToCounts(conversionState.CNCParameters.VerticalAcceleration);
                        var maxZDecel = ZVectorUnitsToCounts(conversionState.CNCParameters.VerticalDeceleration);
                        var projectedZAccel = accel * unitVector.Z;
                        var projectedZDecel = decel * unitVector.Z;

                        accel = Math.Abs(projectedZAccel) > maxZAccel ? (int)Math.Abs(maxZAccel / unitVector.Z) : accel;
                        decel = Math.Abs(projectedZDecel) > maxZDecel ? (int)Math.Abs(maxZDecel / unitVector.Z) : decel;
                    }

                    //Recover Path Vector Parameters
                    result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                    accel,
                                                                    decel,
                                                                    (JerkType)conversionState.CNCParameters.PathJerk));

                    conversionState.IsLastZMotion = false;
                }

                T1LinearMove newSegment = new T1LinearMove(axis, feedRateInCounts, feedRateInCounts);

                result.Add(newSegment.GetSegment());
            }

            return result;
        }
    }
}
