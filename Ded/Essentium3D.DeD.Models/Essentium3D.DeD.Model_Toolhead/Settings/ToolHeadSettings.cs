using Common.Config;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Settings;

namespace Essentium3D.DeD.Model_Toolhead.Settings
{
    public class ToolheadSettings : HseSerializableSettings<ToolheadSettings>, IToolheadSettings
    {
        public int Id { get; set; }
        public double[] Offsets { get; set; } = new double[3];
        public double MaxExtruderErrorMMDefault { get; set; }
        public double MaxExtruderErrorMMPrinting { get; set; }
        public double ToolOffset { get; set; }
        public Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        public double G27_P0_1_Z { get; set; }
        public double NormalXYSpeed { get; set; } = 700;
        public double SlowXYSpeed { get; set; } = 25;
        public double NormalZSpeed { get; set; } = 30;
        public double SlowZSpeed { get; set; } = 5;
        public double NormalESpeed { get; set; } = 8;
        public double SlowESpeed { get; set; } = 2;

        /// <summary>
        /// Timeout for user program response to reset sync axes
        /// </summary>
        public int TimeOut_ResetAxis { get; set; } = 10000;
        public double Z2OffsetFromHome { get; set; } = -6.0;        // mm
        public double Z3OffsetFromHome { get; set; } = -2.2;        // mm

        public double FrontToBackWormDistance = 300;                // Distance between worms from front to back (Z2 - Z)
        public double FrontWormDistance = 400;                      // Distance between worms form side to side (Z3 - Z2)

        public double[] LeftFrontBedLevelPoint { get; set; } = new double[2];
        public double[] RightFrontBedLevelPoint { get; set; } = new double[2];
        public double[] LeftRearBedLevelPoint { get; set; } = new double[2];

        /// <summary>
        /// Timeout for user program response to reset desync axes
        /// </summary>
        public int TimeOut_Desync { get; set; } = 10000;
        public double BuildAreaXMin { get; set; } = 100;
        public double BuildAreaXMax { get; set; } = 300;
        public double BuildAreaYMin { get; set; } = 0;
        public double BuildAreaYMax { get; set; } = 400;
    }
}
