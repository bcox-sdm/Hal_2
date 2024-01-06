using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// 
    /// </summary>
    public class GCodeUtilities
    {
        /// <summary>
        /// Returns involved toolheads depending of the current Print Mode 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        public List<AgitoToolheadBase> GetInvolvedToolHeads(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState) //ConversionStateBase
        {
            List<AgitoToolheadBase> involvedToolHeads = new List<AgitoToolheadBase>();
            switch (conversionState.PrintMode)
            {
                case PrintModeHse.SEQUENTIAL_MODE:
                case PrintModeHse.INDEPENDENT_MODE:
                    involvedToolHeads.Add(toolHeads[node.Machine.ActiveTool]);
                    break;
                case PrintModeHse.COPY_MODE:
                    toolHeads.ForEach(th => involvedToolHeads.Add(th));
                    break;
                case PrintModeHse.MIRROR_MODE:
                    toolHeads.ForEach(th => involvedToolHeads.Add(th));
                    break;
                default:
                    break;
            }

            return involvedToolHeads;
        }
        /// <summary>
        /// Handles E ratio on Segments and internal ConversionState
        /// </summary>
        /// <param name="result"></param>
        /// <param name="registerExtRatio"></param>
        /// <param name="eRatio"></param>
        /// <param name="toolHeadId"></param>
        public void SetERatio(List<CNCSegment> result, Register registerExtRatio, int eRatio, int toolHeadId, IConversionState conversionState)
        {
            if (conversionState.LastEratio[toolHeadId] != eRatio) //Check if E ratio is different from 0
            {
                result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       eRatio,
                       registerExtRatio.PortId));

            }
            conversionState.LastEratio[toolHeadId] = eRatio;
        }
        public List<CNCSegment> GenerateParkSegments(ParkOptions park, IToolhead toolHead, int? feedrateOverride = null)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            Axis xAxis = (Axis)toolHead.X;
            Axis yAxis = (Axis)toolHead.Y;
            int feedrate = xAxis.ConvertToCounts(feedrateOverride ?? toolHead.ParkParameters[park][(int)ParkArgs.XYSpeed]);

            List<AxisMove> axisMotions = new List<AxisMove>();
            axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[park][(int)ParkArgs.X]) });
            axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[park][(int)ParkArgs.Y]) });
            T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);

            result.Add(newSegment.GetSegment());

            return result;
        }





        public List<CNCSegment> GenerateWipeSegments(WipeOptions wipeOptions, List<AgitoToolheadBase> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            //List<AgitoToolheadBase> tools = (from toolhead in toolHeads select toolhead).ToList();

            // Scale feedrate to match multiple toolheads motion
            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / toolHeads.Count);

            // Iterate over each of the motions
            for (int i = 0; i < toolHeads[0].WipeMoves[wipeOptions].Count; ++i)
            {
                List<AxisMove> axisMotions = new List<AxisMove>();

                WipeParameters wp = new WipeParameters();

                // Iterate through all toolheads for parallel motion
                foreach (AgitoToolheadBase toolHead in toolHeads)
                {
                    wp = new WipeParameters()
                    {
                        wipePosition = toolHead.WipePosition[wipeOptions],
                        wipeFeedrate = toolHead.WipeFeedrate[wipeOptions],
                        wipeMoves = toolHead.WipeMoves[wipeOptions]
                    };


                    Axis xAxis = (Axis)toolHead.X;
                    Axis yAxis = (Axis)toolHead.Y;

                    // Get Wipe origin
                    double[] wipePosition = wp.wipePosition;

                    // Get Wipe Moves around origin
                    double[] wipeMove = wp.wipeMoves[i];

                    axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wipePosition[0] + wipeMove[0]) });
                    axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wipePosition[1] + wipeMove[1]) });
                }

                int wipeFeedrateCounts = toolHeads[0].X.ConvertToCounts(wp.wipeFeedrate * feedrateMultiplier);
                T1LinearMove newSegment = new T1LinearMove(axisMotions, wipeFeedrateCounts, wipeFeedrateCounts);
                result.Add(newSegment.GetSegment());
            }

            if (result.Count > 0)
            {
                result.Last().EndVelocity = 0;
            }

            return result;
        }
        /// <summary>
        /// Returns list of segments containing the configuration for path vector parameters
        /// </summary>
        /// <param name="toolHead"></param>
        /// <returns></returns>
        public static List<CNCSegment> GetPathVectorParameters(AgitoToolheadBase toolHead, CncSettingsCommon cncParameters)
        {
            List<CNCSegment> configuration = new List<CNCSegment>();
            var axis = toolHead.X as Axis;

            int pathVectorUnitsToCounts(double x) => axis.ConvertToCounts(x);
            T5SetVectorParams vectorConfiguration = new T5SetVectorParams(cncParameters.AgitoInternalFeedRateOverride,
                                                                        pathVectorUnitsToCounts(cncParameters.PathAcceleration),
                                                                        pathVectorUnitsToCounts(cncParameters.PathDeceleration),
                                                                        (int)cncParameters.PathJerk);
            CNCSegment vectorParamsSegments = vectorConfiguration.GetSegment();
            vectorParamsSegments.GcodeSource = "; Path Vector Params";
            configuration.Add(vectorParamsSegments);
            return configuration;
        }


        /// <summary>
        /// Returns list of segments containing the configuration for jump Velocity
        /// </summary>
        /// <param name="toolHead"></param>
        /// <returns></returns>
        public static List<CNCSegment> GetJumpVelocityParameters(AgitoToolheadBase toolHead)
        {
            // Initialize auxiliary lists
            List<CNCSegment> configuration = new List<CNCSegment>();
            List<AxisMove> auxMoves = new List<AxisMove>();

            // Get Jump Velocities from the Axis information
            Axis axis = (Axis)toolHead.X;
            auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
            axis = (Axis)toolHead.Y;
            auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
            axis = (Axis)toolHead.Z;
            auxMoves.Add(new AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });

            //Create Segment and return
            T15SetMaximalVelocityJumpParams jumpVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, VelocityJumpMode.ApplyJumpMode);
            CNCSegment jumpVelocitySegment = jumpVelocityConfiguration.GetSegment();
            jumpVelocitySegment.GcodeSource = "; Jump Velocity ";
            configuration.Add(jumpVelocitySegment);

            return configuration;
        }
    }
}
