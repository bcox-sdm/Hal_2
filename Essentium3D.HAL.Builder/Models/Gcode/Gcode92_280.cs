using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Enumerations;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public class Gcode92_240 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;

            var result = new List<CNCSegment>();
            var axis = new List<AxisMove>();
            var postCommands = new List<CNCSegment>();
            var gCodeUtilites = new GCodeUtilities();
            var isZadded = false;
            var involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, cs);

            // Buffer Motions
            foreach (var toolHead in involvedToolHeads)
            {
                var xAxis = toolHead._x;
                var yAxis = toolHead._y;
                var zAxis = (Axis)toolHead.Z;
                var eAxis = (AgitoExtruder)toolHead.Extruder;
                var registerExtRatio = eAxis.CncRatio;
                var registerExtTarget = eAxis.CncTarget;
                var registerMotionMode = eAxis.CncMotionMode;
                var registerExtSpeed = eAxis.CncSpeed;

                if (node.Arguments.ContainsKey('X'))
                {
                    throw new System.Exception($@"JJF -- What do we want to do with copy mode here?");

                    var xOffset =/* conversionState.PrintMode == PrintMode.COPY_MODE ? conversionState.CopyModeXOffset[(int)toolHead.ID] :*/ 0;

                    axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X + xOffset) });
                }
                if (node.Arguments.ContainsKey('Y'))
                {
                    axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y) });
                }
                if (node.Arguments.ContainsKey('Z'))
                {
                    if (isZadded)
                        axis.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z) });
                }
                if (node.Arguments.ContainsKey('E'))
                {
                    var targetPosition = eAxis.ConvertToCounts(node.E);
                    var writePosition = CNCSegmentTypes.Get_T9_WriteToUserArray(registerExtTarget.ArrayType, registerExtTarget.Index, targetPosition, registerExtTarget.PortId);
                    var writeSetMode = CNCSegmentTypes.Get_T9_WriteToUserArray(registerMotionMode.ArrayType, registerMotionMode.Index, (int)ExtruderMotionModeType.SET_POSITION, registerMotionMode.PortId);

                    result.Add(writePosition);
                    result.Add(writeSetMode);

                    // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                    var waitExtruder = CNCSegmentTypes.Get_T12_WaitUsingArray(registerExtTarget.ArrayType,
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
                var newSegment = new T13SetPositions(axis);

                result.Add(newSegment.GetSegment());
            }

            return result;
        }
    }
    /// <summary>
    /// Set Position
    /// </summary>
    public class Gcode92_280 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;

            var result = new List<CNCSegment>();
            var axis = new List<AxisMove>();
            var postCommands = new List<CNCSegment>();
            var gCodeUtilites = new GCodeUtilities();
            var isZadded = false;
            var involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, cs);

            // Buffer Motions
            foreach (var toolHead in involvedToolHeads)
            {
                var xAxis = toolHead._x;
                var yAxis = toolHead._y;
                var zAxis = (Axis)toolHead.Z;
                var eAxis = (AgitoExtruder)toolHead.Extruder;
                var registerExtRatio = eAxis.CncRatio;
                var registerExtTarget = eAxis.CncTarget;
                var registerMotionMode = eAxis.CncMotionMode;
                var registerExtSpeed = eAxis.CncSpeed;

                if (node.Arguments.ContainsKey('X'))
                {
                    throw new System.Exception($@"JJF -- What do we want to do with copy mode here?");

                    var xOffset =/* conversionState.PrintMode == PrintMode.COPY_MODE ? conversionState.CopyModeXOffset[(int)toolHead.ID] :*/ 0;

                    axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X + xOffset) });
                }
                if (node.Arguments.ContainsKey('Y'))
                {
                    axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y) });
                }
                if (node.Arguments.ContainsKey('Z'))
                {
                    if (isZadded)
                        axis.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z) });
                }
                if (node.Arguments.ContainsKey('E'))
                {
                    var targetPosition = eAxis.ConvertToCounts(node.E);
                    var writePosition = CNCSegmentTypes.Get_T9_WriteToUserArray(registerExtTarget.ArrayType, registerExtTarget.Index, targetPosition, registerExtTarget.PortId);
                    var writeSetMode = CNCSegmentTypes.Get_T9_WriteToUserArray(registerMotionMode.ArrayType, registerMotionMode.Index, (int)ExtruderMotionModeType.SET_POSITION, registerMotionMode.PortId);

                    result.Add(writePosition);
                    result.Add(writeSetMode);

                    // Add Wait for command to post Commands List (Buffer Motion Commands first and later wait for both)
                    var waitExtruder = CNCSegmentTypes.Get_T12_WaitUsingArray(registerExtTarget.ArrayType,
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
                var newSegment = new T13SetPositions(axis);

                result.Add(newSegment.GetSegment());
            }

            return result;
        }
    }
}
