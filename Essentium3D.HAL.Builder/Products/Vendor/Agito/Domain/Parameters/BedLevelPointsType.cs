using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class BedLevelPointsType : IConfigParameters
    {
        /// <summary>
        /// Bed Leveling points. XY values are used for sampleing and the Z value is the result of the last Bed Level. 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<double[]> Points { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}