using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class CalibrationParametersType : IConfigParameters
    {
        /// <summary>
        /// Starting point per toolhead defined in X,Y,Z coordiantes
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double[][] ToolheadStartPoint { get; set; }

        /// <summary>
        /// Sets the minimum bed height for touch routine, triggers an error if bed position reaches this value.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double MinZ { get; set; }

        /// <summary>
        /// Number of probes
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int FlatNumberOfPoints { get; set; }

        /// <summary>
        /// Distance between individual probes
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double FlatIncrement { get; set; }

        /// <summary>
        /// Diameter of Flat Button
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double FlatButtonDiameter { get; set; }

        /// <summary>
        /// Safe distance before starting Calibration routine
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double SafeDistance { get; set; }

        /// <summary>
        /// Default XY Speed for Calibration routine
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineXYSpeed { get; set; }

        /// <summary>
        /// Default Z Speed for Calibration routine
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double RoutineZSpeed { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}