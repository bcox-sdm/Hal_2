using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class VacuumBedConfigType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public char VaccumBedPort { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int VaccumBedOutput { get; set; }

        [JsonProperty(Required = Required.Always)]
        public char PressureSensorPort { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int PressureSensorInput { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}