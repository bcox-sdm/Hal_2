using Essentium3D.HAL.Builder.Models;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public class FilamentSwapSettings240 : HseSerializableSettings<FilamentSwapSettings240>
    {
        public virtual Dictionary<string, double[]> Materials { get; set; } = new Dictionary<string, double[]>()
        {
            ["None"] = new double[] { 100, 100, 100 },
            ["TPU"] = new double[] { 250, 260, 260 },
            ["PCTG"] = new double[] { 270, 280, 280 },
            ["HTN"] = new double[] { 300, 320, 330 },
            ["HTNCF"] = new double[] { 260, 285, 300 },
            ["S10"] = new double[] { 245, 245, 245 },
            ["ULTEM"] = new double[] { 360, 370, 370 },
        };
    }
}