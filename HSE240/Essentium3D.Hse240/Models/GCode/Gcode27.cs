using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Gnode;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;

namespace Essentium3D.Hse240.Models
{
    /// <summary>
    /// Park the nozzle at a predefined XYZ position
    /// </summary>
    class Gcode27 : GcodeBase
    {
        private readonly GnodeFactory _gnodeFactory = new GnodeFactory();
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionState;
            List<CNCSegment> result = new List<CNCSegment>();
            

            foreach (AgitoToolheadBase toolHead in toolHeads)
            {
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                conversionState.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID);
            }

            Axis zAxis = (Axis)toolHeads[0].Z;

            if (node.Arguments.ContainsKey('P'))
            {
                int zAction = (int)node.Arguments['P'];
                switch (zAction)
                {
                    case 0:
                        _G27_P0(node, toolHeads, zAxis, result, cs);
                        break;
                    case 1:
                        break;
                    case 2:
                        _G27_P2(node, toolHeads, zAxis, result, cs);
                        break;
                    default:
                        _G27_P2(node, toolHeads, zAxis, result, cs);
                        break;
                }

            }
            else
                _G27_P2(node, toolHeads, zAxis, result, cs);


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

            // Initialize head ID to 0 so case of no Tcommand with act on T0.
            int toolHeadID = node.Arguments.ContainsKey('T') ? (int)node.Arguments['T'] : 0;

            _G27_XY_Move(node, toolHeads, result);

            return result;
        }

        private void _G27_XY_Move(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, List<CNCSegment> result)
        {
            ParkOptions prkOptions = ParkOptions_Scode(node);

            // Initialize head ID to 0 so case of no Tcommand with act on T0.
            int toolHeadID = node.Arguments.ContainsKey('T') ? (int)node.Arguments['T'] : 0;

            AgitoToolheadBase toolHead = toolHeads[toolHeadID];

            var xAxis = toolHead.X;
            var yAxis = toolHead.Y;
            int feedrate = xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.XYSpeed]);

            List<AxisMove> axisMotions = new List<AxisMove>();
            axisMotions.Add(new AxisMove() { Port = (xAxis as AgitoMainAxis).PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.X]) });
            axisMotions.Add(new AxisMove() { Port = (yAxis as AgitoMainAxis).PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[prkOptions][(int)ParkArgs.Y]) });
            T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);
            result.Add(newSegment.GetSegment());
        }

        private void _G27_P0(Gnode.Gnode gnode, List<AgitoToolheadBase> ths, Axis z, List<CNCSegment> results, IConversionState conversionState)
        {
            var cs = conversionState as ConversionState;
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

            if (cs.LastBedPositionInCounts > verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]))
                return;

            // Return early if the new Z position is above the previous position or below the position limits
            int newZPositionCnts = verticalVectorUnitsToCounts(ths[0].G27_P0_1_Z);
            if (newZPositionCnts < cs.LastBedPositionInCounts || verticalVectorUnitsToCounts(z.MaxPositionLimit) <= newZPositionCnts)
                return;

            // Add Vertical Vector Params if needed
            if (!cs.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(cs.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(cs.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(cs.CNCParameters.VerticalDeceleration),
                                                               (JerkType)cs.CNCParameters.VerticalJerk));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { newZPositionCnts },
                feedRate, endSpeed: 0));
            cs.IsLastZMotion = true;
        }

        private void _G27_P1(Gnode.Gnode gnode, List<AgitoToolheadBase> ths, Axis z, List<CNCSegment> results, IConversionState conversionState)
        {
            var cs = conversionState as ConversionState;

            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

            // Return early if the new Z position is above the previous position or below the position limits
            int newZPositionCnts = verticalVectorUnitsToCounts(ths[0].G27_P0_1_Z);
            if (newZPositionCnts < cs.LastBedPositionInCounts || verticalVectorUnitsToCounts(z.MaxPositionLimit) <= newZPositionCnts)
                return;

            // Add Vertical Vector Params if needed
            if (!cs.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(cs.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(cs.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(cs.CNCParameters.VerticalDeceleration),
                                                               (JerkType)cs.CNCParameters.VerticalJerk));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { newZPositionCnts },
                feedRate, endSpeed: 0));
            cs.IsLastZMotion = true;
        }

        private void _G27_P2(Gnode.Gnode gnode, List<AgitoToolheadBase> ths, Axis z, List<CNCSegment> results, IConversionState conversionState)
        {
            var cs = conversionState as ConversionState;

            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

            // Return early if the new Z position is above the previous position or below the position limits
            int newZPositionCnts = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]) + cs.LastBedPositionInCounts;
            if (newZPositionCnts < cs.LastBedPositionInCounts || verticalVectorUnitsToCounts(z.MaxPositionLimit) <= newZPositionCnts)
                return;

            // Add Vertical Vector Params if needed
            if (!cs.IsLastZMotion) //Check if first Z Motion
            {
                results.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(cs.CNCParameters.AgitoInternalFeedRateOverride,
                                                               verticalVectorUnitsToCounts(cs.CNCParameters.VerticalAcceleration),
                                                               verticalVectorUnitsToCounts(cs.CNCParameters.VerticalDeceleration),
                                                               (JerkType)cs.CNCParameters.VerticalJerk));
            }

            // Add Z Motion
            int feedRate = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.ZSpeed]);
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { newZPositionCnts },
                feedRate, endSpeed: 0));
            cs.IsLastZMotion = true;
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
