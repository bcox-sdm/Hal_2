using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes
{
    /// <summary>
    /// Set Position
    /// </summary>
    class Gcode92 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axis = new List<AxisMove>();
            List<CNCSegment> postCommands = new List<CNCSegment>();
            GCodeUtilities gCodeUtilites = new GCodeUtilities();

            bool isZadded = false;

            // Get involved Tool Heads depending of Print Mode
            List<AgitoToolhead280> involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, conversionState);

            // Buffer Motions
            foreach (AgitoToolhead280 toolHead in involvedToolHeads)
            {

                Axis xAxis = toolHead._x;
                Axis yAxis = toolHead._y;
                Axis zAxis = (Axis)toolHead.Z;
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                Register registerExtTarget = eAxis.CncTarget;
                Register registerMotionMode = eAxis.CncMotionMode;
                Register registerExtSpeed = eAxis.CncSpeed;

                if (node.Arguments.ContainsKey('X'))
                {
                    double xOffset = conversionState.PrintMode == PrintMode.COPY_MODE ? conversionState.CopyModeXOffset[(int)toolHead.ID] : 0;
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
