using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;

namespace Essentium3D.Hse.Interfaces.Settings
{
    public interface IToolheadSettings
    {
        int Id { get; set; }
        double[] Offsets { get; set; }
        double MaxExtruderErrorMMDefault { get; set; }
        double MaxExtruderErrorMMPrinting { get; set; }
        double ToolOffset { get; set; }
        Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        double G27_P0_1_Z { get; set; }
    }
}
