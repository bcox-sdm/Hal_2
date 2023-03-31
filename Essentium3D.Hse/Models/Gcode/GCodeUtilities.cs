using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Keywords;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using AgitoDomain=Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

namespace Essentium3D.Hse.Models
{
    public class GCodeUtilities
    {
        /// <summary>
        /// Returns an int from a string, such as 3 from "DUserParam[3]"
        /// </summary>
        /// <param name="register"></param>
        /// <returns></returns>
        public int GetRegisterIntFromString(string register)
        {
            return int.Parse(Regex.Match(register, @"\d+").Value);
        }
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
        public void SetERatio(List<CNCSegment> result, AgitoDomain.Register registerExtRatio, int eRatio, int toolHeadId, IConversionState conversionState)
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

            List<AgitoDomain.AxisMove> axisMotions = new List<AgitoDomain.AxisMove>();
            axisMotions.Add(new AgitoDomain.AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[park][(int)ParkArgs.X]) });
            axisMotions.Add(new AgitoDomain.AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[park][(int)ParkArgs.Y]) });
            T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);

            result.Add(newSegment.GetSegment());

            return result;
        }

        public class WipeParameters
        {
            public double[] wipePosition;
            public double wipeFeedrate;
            public List<double[]> wipeMoves;
        }

        public static WipeParameters GetWipeParameters(int wipeID, AgitoToolheadBase toolHead)
        {
            WipeParameters wp = new WipeParameters();

            switch (wipeID)
            {
                case 0:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Blade];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Blade];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Blade];
                    break;
                case 1:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Brush];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Brush];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Brush];
                    break;
                case 2:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Both];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Both];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Both];
                    break;
                default:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Blade];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Blade];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Blade];
                    break;
            }

            return wp;
        }

        public List<CNCSegment> GenerateWipeSegments(int wipeID, List<AgitoToolheadBase> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolheadBase> tools = (from toolhead in toolHeads select toolhead).ToList();

            WipeParameters wp_test = GetWipeParameters(wipeID, tools[0]);
            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / tools.Count);
            int wipeFeedrateCounts = tools[0].X.ConvertToCounts(wp_test.wipeFeedrate * feedrateMultiplier);

            for (int i = 0; i < tools[0].WipeMoves[(WipeOptions)wipeID].Count; ++i)
            {
                List<AgitoDomain.AxisMove> axisMotions = new List<AgitoDomain.AxisMove>();

                foreach (AgitoToolheadBase toolHead in tools)
                {
                    WipeParameters wp = GetWipeParameters(wipeID, toolHead);

                    AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                    AgitoDomain.Register registerExtRatio = eAxis.CncRatio;
                    //SetERatio(result, registerExtRatio, 0, toolHead.getId());
                    Axis xAxis = (Axis)toolHead.X;
                    Axis yAxis = (Axis)toolHead.Y;

                    double[] wipePosition = wp.wipePosition;
                    double[] wipeMove = wp.wipeMoves[i];

                    axisMotions.Add(new AgitoDomain.AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wipePosition[0] + wipeMove[0]) });
                    axisMotions.Add(new AgitoDomain.AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wipePosition[1] + wipeMove[1]) });
                }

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
            List<AgitoDomain.AxisMove> auxMoves = new List<AgitoDomain.AxisMove>();

            // Get Jump Velocities from the Axis information
            Axis axis = (Axis)toolHead.X;
            auxMoves.Add(new AgitoDomain.AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
            axis = (Axis)toolHead.Y;
            auxMoves.Add(new AgitoDomain.AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });
            axis = (Axis)toolHead.Z;
            auxMoves.Add(new AgitoDomain.AxisMove() { Port = axis.PortId, TargetPosition = axis.ConvertToCounts(axis.JumpVelocity) });

            //Create Segment and return
            T15SetMaximalVelocityJumpParams jumpVelocityConfiguration = new T15SetMaximalVelocityJumpParams(auxMoves, AgitoDomain.VelocityJumpMode.ApplyJumpMode);
            CNCSegment jumpVelocitySegment = jumpVelocityConfiguration.GetSegment();
            jumpVelocitySegment.GcodeSource = "; Jump Velocity ";
            configuration.Add(jumpVelocitySegment);

            return configuration;
        }
    }
}
