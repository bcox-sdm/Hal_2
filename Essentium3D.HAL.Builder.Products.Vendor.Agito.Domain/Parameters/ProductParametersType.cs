using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class ProductParametersType : IConfigParameters
    {
        /// <summary>
        /// Wait time after starting Z home to start XY home
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int HomeWaitZ { get; set; }

        /// <summary>
        /// Number of segments that could be stored during conversion
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int ComputerBufferSize { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string DefaultTextEditor { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int? StreamBufferSize { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int StatusRefreshPeriod { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool WaitForCooldownOnResume { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool EnableBeastModeExtrusion { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}