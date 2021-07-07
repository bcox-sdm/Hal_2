using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class UserParametersType : IConfigParameters
    {
        //TODO: Maybe add Toolhead Offsets
        /// <summary>
        /// Standby Temperature for H0
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double StanbyTemp_H0 { get; set; }

        /// <summary>
        /// Standby Temperature for H1
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double StanbyTemp_H1 { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double XYDistance { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double ZDistance { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double EDistance { get; set; }

        /// <summary>
        /// Stores the default distance that is used in Z to move before motions of X and Y
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double SafeZDistance { get; set; }

        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double XYSpeed { get; set; }

        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double ZSpeed { get; set; }

        /// <summary>
        /// Stores the default speed to move on E
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double ESpeed { get; set; }

        /// <summary>
        /// Period in ms for print buffer refill loop
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int? PrintLoopPeriod { get; set; }

        /// <summary>
        /// Temperature in celsius for bellow park to activate on
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int? BellowParkThresholdTemp { get; set; }

        /// <summary>
        /// Period in ms for thales bellow park timer to poll for HT temps
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int? BellowParkTimer { get; set; }

        /// <summary>
        /// If true, the Open Door state will not do an initial check for the z-prime sensor functionality
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool? BypassOpenDoorZPrimeCheck { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}