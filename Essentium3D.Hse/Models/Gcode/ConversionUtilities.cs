using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Essentium3D.Agito.Core.Keywords;
using Microsoft.AspNetCore.Http;
using System.Runtime.CompilerServices;
using Essentium3D.Hse.Interfaces.ToolHeads;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// 
    /// </summary>
    public static class ConversionUtilities
    {
        private static double _pathCountsPerUnitsRatio = 1.0;
        private static double _verticalCountsPerUnitsRatio = 1.0;

        public static int PathUnitsToCounts(double units) => (int)(units * _pathCountsPerUnitsRatio);
        public static int VerticalUnitsToCounts(double units) => (int)(units * _verticalCountsPerUnitsRatio);

        public static void ConfigurePathUnitsConversion(double countsPerUnitRatio)
        {
            _pathCountsPerUnitsRatio = countsPerUnitRatio;
        }

        public static void ConfigureVerticalUnitsConversion(double countsPerUnitRatio)
        {
            _verticalCountsPerUnitsRatio = countsPerUnitRatio;
        }

        public static List<CNCSegment> GenerateParkSegments(ParkOptions park, IToolhead toolHead, int? feedrateOverride = null)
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

        public static List<CNCSegment> GenerateWipeSegments(WipeOptions wipeOption, List<AgitoToolheadBase> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            //List<AgitoToolheadBase> tools = (from toolhead in toolHeads select toolhead).ToList();

            // Scale feedrate to match multiple toolheads motion
            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / toolHeads.Count);

            // Iterate over each of the motions
            for (int i = 0; i < toolHeads[0].WipeMoves[wipeOption].Count; ++i)
            {
                List<AxisMove> axisMotions = new List<AxisMove>();

                WipeParameters wp = new WipeParameters();

                // Iterate through all toolheads for parallel motion
                foreach (AgitoToolheadBase toolHead in toolHeads)
                {
                    wp = new WipeParameters()
                    {
                        wipePosition = toolHead.WipePosition[wipeOption],
                        wipeFeedrate = toolHead.WipeFeedrate[wipeOption],
                        wipeMoves = toolHead.WipeMoves[wipeOption]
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

                int wipeFeedrateCounts = PathUnitsToCounts(wp.wipeFeedrate * feedrateMultiplier);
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
        public static List<CNCSegment> GetPathVectorParameters(double accel, double decel, int feedrateOverride = 100, JerkType jerk = JerkType.No_Jerk)
        {
            List<CNCSegment> configuration = new List<CNCSegment>();

            T5SetVectorParams vectorConfiguration = new T5SetVectorParams(feedrateOverride,
                                                                        PathUnitsToCounts(accel),
                                                                        PathUnitsToCounts(decel),
                                                                        (int)jerk);
            CNCSegment vectorParamsSegments = vectorConfiguration.GetSegment();
            vectorParamsSegments.GcodeSource = "; Path Vector Params";
            configuration.Add(vectorParamsSegments);
            return configuration;
        }
        
        /// <summary>
        /// Returns list of segments containing the configuration for vertical vector parameters
        /// </summary>
        /// <param name="toolHead"></param>
        /// <returns></returns>
        public static List<CNCSegment> GetVerticalVectorParameters(double accel, double decel, int feedrateOverride = 100, JerkType jerk = JerkType.No_Jerk)
        {
            List<CNCSegment> configuration = new List<CNCSegment>();

            T5SetVectorParams vectorConfiguration = new T5SetVectorParams(feedrateOverride,
                                                                        VerticalUnitsToCounts(accel),
                                                                        VerticalUnitsToCounts(decel),
                                                                        (int)jerk);
            CNCSegment vectorParamsSegments = vectorConfiguration.GetSegment();
            vectorParamsSegments.GcodeSource = "; Vertical Vector Params";
            configuration.Add(vectorParamsSegments);
            return configuration;
        }

    }
}
