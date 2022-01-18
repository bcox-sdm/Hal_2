using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class BuildVolumeLightsConfigType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public char BuildVolumeLights1Port { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int BuildVolumeLights1Output { get; set; }

        [JsonProperty(Required = Required.Always)]
        public char BuildVolumeLights2Port { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int BuildVolumeLights2Output { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}