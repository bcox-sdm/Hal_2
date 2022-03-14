using Essentium3D.HAL.Builder.Models;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public class BedMapResultSettings : HseSerializableSettings
    {
        /// <summary>
        /// Stores BedMap results for T0
        /// </summary>
        public virtual List<double[]> BedMapResultsT0 { get; set; }

        /// <summary>
        /// Stores BedMap results for T1
        /// </summary>
        public virtual List<double[]> BedMapResultsT1 { get; set; }
    }
}
