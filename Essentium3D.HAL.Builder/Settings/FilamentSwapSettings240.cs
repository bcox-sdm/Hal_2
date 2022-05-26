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

                ["None"] = new double[] { 100, 100, 100, 7.5, 5.5, 7.5 },
                ["TPU"] = new double[] { 250, 260, 260, 7.5, 5.5, 7.5 },
                ["PCTG"] = new double[] { 270, 280, 280, 7.5, 5.5, 7.5 },
                ["HTN"] = new double[] { 300, 320, 330, 7.5, 5.5, 7.5 },
                ["HTNCF"] = new double[] { 260, 285, 300, 7.5, 5.5, 7.5 },
                ["S10"] = new double[] { 245, 245, 245, 7.5, 5.5, 7.5 },
                ["ULTEM"] = new double[] { 360, 370, 370, 7.5, 5.5, 7.5 }
            };
        }
    }
}