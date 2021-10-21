using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class BeastModeParametersType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public bool EnableBeastModeExtrusion { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int JamCounterThreshold { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int JamTimePeriod { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}