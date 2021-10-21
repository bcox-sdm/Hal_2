using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class CNCParametersType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public double PathAcceleration { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double PathDeceleration { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double PathJerk { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double VerticalAcceleration { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double VerticalDeceleration { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double VerticalJerk { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double HomingXYSpeed { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool ApplyJumpVelocity { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int AgitoInternalFeedRateOverride { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double[] CopyModeXOffset { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool UseDecelSmoothing { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int DecelSmoothingLookBack { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool UseSmoothLookAhead { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double AccelRatio_SmoothLookAhead { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MirrorModeCenter { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int ToolHeadSafeDistance { get; set; }

        /// <summary>
        /// Period in ms for print buffer refill loop
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int? PrintLoopPeriod { get; set; }

        /// <summary>
        /// Number of segments that could be stored during conversion
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int ComputerBufferSize { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int? StreamBufferSize { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}