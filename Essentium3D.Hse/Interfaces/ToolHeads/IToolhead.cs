using Essentium3D.Support.Interfaces;
using System.Collections.Generic;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces.Settings;

namespace Essentium3D.Hse.Interfaces.ToolHeads
{
    public interface IToolhead
    {
        IToolheadSettings Settings { get; }
        int ID { get; }
        IMainAxis X { get; }
        IMainAxis Y { get; }
        IMainAxis Z { get; }
        IExtruder Extruder { get; }
        double Speed { get; }
        Dictionary<ParkOptions, double[]> ParkParameters { get; set; }
        public double G27_P0_1_Z { get; set; }
        double[] Offsets { get; set; }
        bool IsInMotion { get; }
        bool IsHoming { get; }
        bool IsHomeSuccessful { get; }
    }
}
