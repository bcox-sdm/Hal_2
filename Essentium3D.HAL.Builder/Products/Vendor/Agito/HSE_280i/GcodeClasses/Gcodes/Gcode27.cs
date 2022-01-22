using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeClasses.Gcodes
{
    /// <summary>
    /// Park the nozzle at a predefined XYZ position
    /// </summary>
    class Gcode27 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            GCodeUtilities gCodeUtilites = new GCodeUtilities();

            foreach (AgitoToolhead280 toolHead in toolHeads)
            {
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, conversionState);
            }

            Axis zAxis = (Axis)toolHeads[0].Z;

            if (node.Arguments.ContainsKey('P'))
            {
                int zAction = (int)node.Arguments['P'];
                switch (zAction)
                {
                    case 0:
                        _G27_P0(node, toolHeads, zAxis, result, conversionState);
                        break;
                    case 1:
                        break;
                    case 2:
                        _G27_P2(node, toolHeads, zAxis, result, conversionState);
                        break;
                    default:
                        _G27_P2(node, toolHeads, zAxis, result, conversionState);
                        break;
                }

            }
            else
                _G27_P2(node, toolHeads, zAxis, result, conversionState);


            int pathVectorUnitsToCounts(double x) => ((Axis)toolHeads[0].X).ConvertToCounts(x);
            if (conversionState.IsLastZMotion) //Check if last is Z Motion
            {
                //Recover Path Vector Parameters
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                pathVectorUnitsToCounts(conversionState.CNCParameters.PathAcceleration),
                                                                pathVectorUnitsToCounts(conversionState.CNCParameters.PathDeceleration),
                                                                (JerkType)conversionState.CNCParameters.PathJerk));

                conversionState.IsLastZMotion = false;
            }

            _G27_XY_Move(node, toolHeads, result);

            return result;
        }

        private void _G27_XY_Move(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, List<CNCSegment> result)
        {
            ParkOptions prkOptions = ParkOptions_Scode(node);

            if (node.Arguments.ContainsKey('T')) // Specific head is selected
            {
                AgitoToolhead280 toolHead = toolHeads[(int)node.Arguments['T']];

                Axis xAxis = toolHead._x;
                Axis yAxis = toolHead._y;
                int feedrate = xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.XYSpeed]);

                List<AxisMove> axisMotions = new List<AxisMove>();
                axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.X]) });
                axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.Y]) });
                T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);
                result.Add(newSegment.GetSegment());
            }
            else // All Heads move
            {
                List<AgitoToolhead280> tools = (from toolhead in toolHeads
                                             select toolhead as AgitoToolhead280).ToList();

                double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / tools.Count);
                double parkSpeed = tools[0].ParkParameters[prkOptions][(int)ParkArgs.XYSpeed];
                int feedrate = ((Axis)tools[0].X).ConvertToCounts(parkSpeed * feedrateMultiplier);

                List<AxisMove> axisMotions = new List<AxisMove>();

                foreach (AgitoToolhead280 toolHead in tools)
                {
                    Axis xAxis = toolHead._x;
                    Axis yAxis = toolHead._y;

                    axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.X]) });
                    axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.Y]) });
                }

                T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);
                result.Add(newSegment.GetSegment());
            }
        }

        private void _G27_P0(Gnode.Gnode gnode, List<AgitoToolhead280> ths, Axis z, List<CNCSegment> results, ConversionState conversionState)
        {
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);
            if (conversionState.LastPosition[(int)z.PortId] > verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]))
                return;

            // Add Vertical Vector Params if needed
            if (!conversionState.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalDeceleration),
                                                               (JerkType)conversionState.CNCParameters.VerticalJerk));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            double newZPosition = ths[0].G27_P0_1_Z;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { verticalVectorUnitsToCounts(newZPosition) },
                feedRate, endSpeed: 0));
            conversionState.IsLastZMotion = true;
        }

        private void _G27_P1(Gnode.Gnode gnode, List<AgitoToolhead280> ths, Axis z, List<CNCSegment> results, ConversionState conversionState)
        {
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

            // Add Vertical Vector Params if needed
            if (!conversionState.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalDeceleration),
                                                               (JerkType)conversionState.CNCParameters.VerticalJerk));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            double newZPosition = ths[0].G27_P0_1_Z;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { verticalVectorUnitsToCounts(newZPosition) },
                feedRate, endSpeed: 0));
            conversionState.IsLastZMotion = true;
        }

        private void _G27_P2(Gnode.Gnode gnode, List<AgitoToolhead280> ths, Axis z, List<CNCSegment> results, ConversionState conversionState)
        {
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

            // Add Vertical Vector Params if needed
            if (!conversionState.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(conversionState.CNCParameters.VerticalDeceleration),
                                                               (JerkType)conversionState.CNCParameters.VerticalJerk));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            int newZPositionCnts = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]) + conversionState.LastPosition[(int)z.PortId];
            newZPositionCnts = newZPositionCnts > verticalVectorUnitsToCounts(conversionState.BedParameters.MaxLimit) ?
                verticalVectorUnitsToCounts(conversionState.BedParameters.MaxLimit) : newZPositionCnts;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { newZPositionCnts },
                feedRate, endSpeed: 0));
            conversionState.IsLastZMotion = true;
        }
        private ParkOptions ParkOptions_Scode(Gnode.Gnode node)
        {
            ParkOptions prkOptions = ParkOptions.G27_M125;      // Default park option
            if (node.Arguments.ContainsKey('S'))                // Select park option from configs based on Scode
            {
                int parkAction = (int)node.Arguments['S'];
                switch (parkAction)
                {
                    case 0:
                        prkOptions = ParkOptions.G27_M125;
                        break;
                    case 1:
                        prkOptions = ParkOptions.Purge;
                        break;
                    case 2:
                        prkOptions = ParkOptions.Door;
                        break;
                    case 3:
                        prkOptions = ParkOptions.Bellows;
                        break;
                }
            }

            return prkOptions;
        }
    }
}
