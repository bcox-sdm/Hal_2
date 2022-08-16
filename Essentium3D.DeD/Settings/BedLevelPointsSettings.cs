using Essentium3D.Hse.Models;
using System.Collections.Generic;

namespace Essentium3D.DeD.Settings
{
    public class BedLevelPointSettings : HseSerializableSettings<BedLevelPointSettings>
    {
        /// <summary>
        /// Bed Leveling points. XY values are used for sampleing and the Z value is the result of the last Bed Level. 
        /// </summary>
        public virtual List<double[]> Points { get; set; } = new List<double[]>()
        {
            new double[]{60, 30, 0},
            new double[]{ 595, 30, 0},
            new double[]{ 375, 250, 0},
            new double[]{ 595, 455, 0},
            new double[]{ 60, 455, 0},
        };
    }
}
