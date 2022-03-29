using Essentium3D.HAL.Builder.Models;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public class BedLevelPointSettings280 : HseSerializableSettings<BedLevelPointSettings280>
    {
        /// <summary>
        /// Bed Leveling points. XY values are used for sampleing and the Z value is the result of the last Bed Level. 
        /// </summary>
        public virtual List<double[]> Points { get; set; } = new List<double[]>()
        {
            new double[]{60, 30, 0},
            new double[]{ 690, 30, 0},
            new double[]{ 375, 250, 0},
            new double[]{ 690, 470, 0},
            new double[]{ 60, 470, 0},
        };
    }
}
