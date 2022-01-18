using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class FilamentFeederConfigType : IConfigParameters
    {

        [JsonProperty(Required = Required.Always)]
        public char[] Port { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double DitherRate { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int DitherWait { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}