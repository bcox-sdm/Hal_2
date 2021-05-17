using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class EventParametersType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public int EventRefreshPeriod { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TimeOut_ResetAxis { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double TimeOut_Desync { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool EnableVersionCheck { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double TimeOut_ResetPrograms { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double JamCounterThreshold { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double JamTimePeriod { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}