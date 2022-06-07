using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Gnode;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse240.Models
{
    /// <summary>
    /// Park the nozzle at a predefined XYZ position
    /// </summary>
    class Gcode27_240 : Gcode
    {
        private readonly GnodeFactory _gnodeFactory = new GnodeFactory();
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            // Create dictionary of Tcodes that can be iterated over so we can switch to the wiping head.  
            var T0 = new Tcode0_240();
            var T1 = new Tcode1_240();
            Dictionary<int, ICodeHse> tCodes = new Dictionary<int, ICodeHse>();
            tCodes.Add(0, T0);
            tCodes.Add(1, T1);

            var cs = conversionState as ConversionState240;
            List<CNCSegment> result = new List<CNCSegment>();
            GCodeUtilities gCodeUtilites = new GCodeUtilities();

            foreach (AgitoToolheadBase toolHead in toolHeads)
            {
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, cs);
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

            // Need to create a gnode for the Tcommand otherwise it will try and feed a G12 to a Tcommand. 
            Gnode.Gnode tnode = _gnodeFactory.CreateGnode($"T{toolHeadID}");

            // Swap tool to same head commanded for wipes.
            List<CNCSegment> tSegments = tCodes[toolHeadID].Convert(tnode, toolHeads, conversionState);
            result.AddRange(tSegments);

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

        private void _G27_P0(Gnode.Gnode gnode, List<AgitoToolheadBase> ths, Axis z, List<CNCSegment> results, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionState240;
            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);
            if (cs.LastPosition[(int)z.PortId] > verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]))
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
            double newZPosition = ths[0].G27_P0_1_Z;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { verticalVectorUnitsToCounts(newZPosition) },
                feedRate, endSpeed: 0));
            cs.IsLastZMotion = true;
        }

        private void _G27_P1(Gnode.Gnode gnode, List<AgitoToolheadBase> ths, Axis z, List<CNCSegment> results, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionState240;

            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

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
            double newZPosition = ths[0].G27_P0_1_Z;
            results.Add(CNCSegmentTypes.Get_T1_LinearMotion(new List<PortId> { z.PortId },
                new int[] { verticalVectorUnitsToCounts(newZPosition) },
                feedRate, endSpeed: 0));
            cs.IsLastZMotion = true;
        }

        private void _G27_P2(Gnode.Gnode gnode, List<AgitoToolheadBase> ths, Axis z, List<CNCSegment> results, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionState240;

            ParkOptions prkOptions = ParkOptions_Scode(gnode);

            int verticalVectorUnitsToCounts(double x) => z.ConvertToCounts(x);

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
            int newZPositionCnts = verticalVectorUnitsToCounts(ths[0].ParkParameters[prkOptions][(int)ParkArgs.Z]) + cs.LastPosition[(int)z.PortId];
            newZPositionCnts = newZPositionCnts > verticalVectorUnitsToCounts(z.MaxPositionLimit) ?
                verticalVectorUnitsToCounts(z.MaxPositionLimit) : newZPositionCnts;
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
