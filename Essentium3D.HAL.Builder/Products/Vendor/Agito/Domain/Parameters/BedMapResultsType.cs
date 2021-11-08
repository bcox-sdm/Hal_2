using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class BedMapResultsType : IConfigParameters
    {
        /// <summary>
        /// Stores BedMap results for T0
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<double[]> BedMapResultsT0 { get; set; }

        /// <summary>
        /// Stores BedMap results for T1
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public List<double[]> BedMapResultsT1 { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}