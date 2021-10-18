using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class BedParametersType : IConfigParameters
    {
        /// <summary>
        /// Wait time after starting Z home to start XY home
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int HomeWaitZ { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double TouchFastSpeed { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double TouchLowSpeed { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double ZHomePosition { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double ZHomeSpeed { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool SkipSyncedZHome { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double ZMinLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double ZMaxLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double ZMaxLimOffset { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double RoughTouchPosition { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MaxZOffsetLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double RoughTouchMinZ { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}