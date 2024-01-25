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
        public double RoutineXYSpeed { get; set; }
        public double RoutineZSpeed { get; set; }
    }
}
