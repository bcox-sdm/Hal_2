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
        public int HomeWait { get; set; }

        /// <summary>
        /// Controls the speed for fast search touch routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double TouchFastSpeed { get; set; }

        /// <summary>
        /// Controls speed for low search touch routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double TouchLowSpeed { get; set; }

        /// <summary>
        /// Bed Home Position
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double HomePosition { get; set; }

        /// <summary>
        /// Minimum allowed position for Bed
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MinLimit { get; set; }

        /// <summary>
        /// Maximum allowed position for Bed
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MaxLimit { get; set; }

        /// <summary>
        /// Relative distance measured from Home Position to help set MaxLimit
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MaxLimOffset { get; set; }

        /// <summary>
        /// X, Y, Z Position for Rough touch Initial Search
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double[] RoughTouchPosition { get; set; }

        /// <summary>
        /// Maximum allowed parallel offset compensation during Bed leveling calculations
        /// Helps to avoid errors on calculation due bad sampling
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MaxOffsetCompensationLimit { get; set; }

        /// <summary>
        /// Min Limit for Rough Touch routine
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoughTouchMinZ { get; set; }

        /// <summary>
        /// Bed Safe distance before starting bed routines (Not include Bed Mapping and ABL)
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double SafeDistanceToBeFixed { get; set; }

        /// <summary>
        /// Default XY Speed for Bed Routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineXYSpeedToBeFixed { get; set; }

        /// <summary>
        /// Default Z Speed for Bed Routines
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineZSpeedToBeFixed { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}