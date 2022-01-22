using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes
{
    /// <summary>
    /// Linear Move
    /// </summary>
    class Gcode1 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            // Local list to collect all commands
            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axis = new List<AxisMove>();
            List<CNCSegment> postCommands = new List<CNCSegment>();
            GCodeUtilities gCodeUtilites = new GCodeUtilities();

            //For Shared Z Axis
            Axis zAxis = (Axis)toolHeads[0].Z;
            bool isZadded = false;

            // Get involved Tool Heads depending of Print Mode
            List<AgitoToolhead280> involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, conversionState);
            double feedRateFactor = Math.Sqrt(1.0 / involvedToolHeads.Count);

            foreach (AgitoToolhead280 toolHead in involvedToolHeads)
            {
                double[] offsets = toolHead.Offsets;
                Axis xAxis = toolHead._x;
                Axis yAxis = toolHead._y;
                // For Independent Z Axis
                // Axis zAxis = zAxis = toolHead.Z;
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                Register registerExtTarget = eAxis.CncTarget;
                Register registerMotionMode = eAxis.CncMotionMode;
                Register registerExtSpeed = eAxis.CncSpeed;


                double xPosition = node.X + offsets[0];
                if (node.Arguments.ContainsKey('X'))
                {
                    switch (conversionState.PrintMode)
                    {
                        case PrintMode.SEQUENTIAL_MODE:
                            break;
                        case PrintMode.COPY_MODE:
                            xPosition += conversionState.CopyModeXOffset[(int)toolHead.ID];
                            break;
                        case PrintMode.MIRROR_MODE:
                            switch (toolHead.ID)
                            {
                                case HSE_ToolHeadID.T0:
                                    xPosition = conversionState.MirrorModeCenter - conversionState.CNCParameters.ToolHeadSafeDistance / 2.0 - xPosition;
                                    break;
                                case HSE_ToolHeadID.T1:
                                    xPosition = conversionState.MirrorModeCenter + conversionState.CNCParameters.ToolHeadSafeDistance / 2.0 + xPosition;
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
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState);
                    if (!isZadded)
                    {
                        // local function for unit conversion
                        int verticalVectorUnitsToCounts(double x) => zAxis.ConvertToCounts(x);

                        // Add Vertical Vector Params if needed
                        if (!conversionState.IsLastZMotion) //Check if first Z Motion
                        {
                            postCommands.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                           verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalAcceleration),
                                                                           verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalDeceleration),
                                                                           (JerkType)conversionState.CNCParameters.VerticalJerk));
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
                        gCodeUtilites.SetERatio(result, registerExtRatio, (int)(eRatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * xAxis.UserUnits.UnitsPerCountRatio * eAxis.UserUnits.CountsPerUnitRatio), (int)toolHead.ID, conversionState);
                    }
                }
                else
                {
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState);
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
