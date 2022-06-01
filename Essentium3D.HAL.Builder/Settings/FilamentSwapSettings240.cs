using Essentium3D.HAL.Builder.Models;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Settings
{
    public class FilamentSwapSettings240 : HseSerializableSettings<FilamentSwapSettings240>
    {
        public virtual Dictionary<string, double[]> Materials { get; set; } = DefaultMaterials();

        private static Dictionary<string, double[]> DefaultMaterials()
        {
            return new Dictionary<string, double[]>()
            {
                // [Material] = { LOADTEMP, UNLOADTEMP, PURGETEMP, LOADUNLOADTORQUE, PRINTTORQUE, PRELOADTORQUE }

                ["None"] = new double[] { 100, 100, 100, 100, 75, 100 },
                ["TPU"] = new double[] { 250, 260, 260, 100, 75, 100 },
                ["PCTG"] = new double[] { 270, 280, 280, 100, 75, 100 },
                ["HTN"] = new double[] { 300, 320, 330, 100, 75, 100 },
                ["HTNCF"] = new double[] { 260, 285, 300, 100, 75, 100 },
                ["S10"] = new double[] { 245, 245, 245, 100, 75, 100 },
                ["ULTEM"] = new double[] { 360, 370, 370, 100, 75, 100 }
            };
        }
    }
}