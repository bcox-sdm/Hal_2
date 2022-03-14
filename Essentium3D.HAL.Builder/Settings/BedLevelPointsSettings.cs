using Essentium3D.HAL.Builder.Models;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Settings
{
    public class BedLevelPointsType : HseSerializableSettings
    {
        /// <summary>
        /// Bed Leveling points. XY values are used for sampleing and the Z value is the result of the last Bed Level. 
        /// </summary>
        public virtual List<double[]> Points { get; set; }

    }
}
