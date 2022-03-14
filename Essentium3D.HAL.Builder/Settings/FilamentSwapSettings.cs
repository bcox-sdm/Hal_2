using Essentium3D.HAL.Builder.Models;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public class FilamentSwapSettings : HseSerializableSettings
    {
        public virtual Dictionary<string, double[]> Materials { get; set; }
    }
}