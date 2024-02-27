using CommonApp;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.DeD.Models
{
    /// <summary>
    /// Move to contact wire to substrate
    /// 
    /// 1) Move to x,y,z if specified, without welding
    /// 2) Feed wire until contact is made with a maximum movement of xxx specified
    /// 3) Parameters X, Y, Z for initial move before wire touch, 
    ///               M: maximum wire extrusion for touch attempt (default 5mm), 
    ///               S: speed for wire extrusion (default 10mm/sec)
    ///     If contact not made before maximum movement, servo control for wire will be turned off to generate an error
    /// 
    /// </summary>
    public class Gcode38 : GcodeBase
    {
        public Register Reg_MoveToTouch { get; set; }
        public Register Reg_MaxMoveToTouch { get; set; }
        public Register Reg_TouchSpeed { get; set; }

        public Gcode38()
        {
            Reg_MoveToTouch = new Register(Registers.Controller101.EXTRUDE_TO_TOUCH);
            Reg_MaxMoveToTouch = new Register(Registers.Controller101.MAX_Z_MOVEMENT_TO_TOUCH);
            Reg_TouchSpeed = new Register(Registers.Controller101.TOUCH_SPEED);
        }

        protected override List<CNCSegment> _convert(Gnode.Gnode node, IConversionState conversionState)
        {
            var toolHeads = conversionState.ToolHeads;
            // Local list to collect all commands
            var result = new List<CNCSegment>();
            var axis = new List<AxisMove>();
            var postCommands = new List<CNCSegment>();
            

            //For Shared Z, extruder Axis
            var zAxis = (Axis)toolHeads[0].Z;
            var eAxis = (AgitoExtruder)toolHeads[0].Extruder;

            // Get involved Tool Heads depending of Print Mode
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);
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

            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                var offsets = toolHead.Offsets;

                conversionState.SetERatio(result, eAxis.CncRatio, 0, (int)toolHead.ID);
                                                                    // Always a move, not a weld.  Do not feed wire during move to probe place
                if (node.Arguments.ContainsKey('X'))
                {
                    var xAxis = toolHead.X as AgitoMainAxis;
                    axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X + offsets[0]) });
                }
                if (node.Arguments.ContainsKey('Y'))
                {
                    var yAxis = toolHead.Y as AgitoMainAxis;
                    axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y + offsets[1]) });
                }
                if (node.Arguments.ContainsKey('Z'))
                {
                    axis.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z + offsets[2]) });
                }
            }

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

            // Add signal to user program to move down to contact wire to substrate and wait until done
            double MaxMovement = (node.Arguments.ContainsKey('M') ? node.Arguments['M'].Value : 5);
            result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(Reg_MaxMoveToTouch.ArrayType,
                                                                Reg_MaxMoveToTouch.Index,
                                                                eAxis.ConvertToCounts(MaxMovement)));
                                                                // Hard code max wire extrusion for now
            double speed = (node.Arguments.ContainsKey('S') ? node.Arguments['S'].Value : 10);
            result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(Reg_TouchSpeed.ArrayType,
                                                                Reg_TouchSpeed.Index,
                                                                eAxis.ConvertToCounts(speed)));
                                                                // Hard code speed for now
                                                                // ToDo put in configuration or add to gcode decoding
            result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(Reg_MoveToTouch.ArrayType,
                                                                Reg_MoveToTouch.Index,
                                                                1));
            result.Add(CNCSegmentTypes.Get_T12_WaitUsingArray(Reg_MoveToTouch.ArrayType,
                                                                Reg_MoveToTouch.Index,
                                                                TriggerType.EqualTo,
                                                                0));
            return result;
        }
    }
}
