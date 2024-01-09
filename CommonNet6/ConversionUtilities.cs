using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;

namespace CommonNet6
{
    /// <summary>
    /// 
    /// </summary>
    public static class ConversionUtilities
    {
        private static double _pathCountsPerUnitsRatio = 1.0;
        private static double _verticalCountsPerUnitsRatio = 1.0;

        public static int PathUnitsToCounts(double units) => (int)(units * _pathCountsPerUnitsRatio);
        public static int PathCountsToUnits(double units) => (int)(units / _pathCountsPerUnitsRatio);
        public static int VerticalUnitsToCounts(double units) => (int)(units * _verticalCountsPerUnitsRatio);
        public static int VerticalCountsToUnits(double units) => (int)(units / _verticalCountsPerUnitsRatio);

        public static void ConfigurePathUnitsConversion(double countsPerUnitRatio)
        {
            _pathCountsPerUnitsRatio = countsPerUnitRatio;
        }

        public static void ConfigureVerticalUnitsConversion(double countsPerUnitRatio)
        {
            _verticalCountsPerUnitsRatio = countsPerUnitRatio;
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
