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
        [JsonProperty(Required = Required.Always)]
        public double T0StartX { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double T0StartY { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double T0StartZ { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double T1StartX { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double T1StartY { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double T1StartZ { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty(Required = Required.Always)]
        public CalibrationType T0CalibrationMethod { get; set; }

        [JsonConverter(typeof(StringEnumConverter))]
        [JsonProperty(Required = Required.Always)]
        public CalibrationType T1CalibrationMethod { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double CoarseIncrement { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double FineIncrement { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CoastGridN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FineGridN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double CoarseIncrementSmall { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double FineIncrementSmall { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int CoastGridNSmall { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FineGridNSmall { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double minZ { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double refTemp { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double refTemp1 { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int FlatN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double FlatIncrement { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double FlatButtonDiameter { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double HozzleTipDiameter { get; set; }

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