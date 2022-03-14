using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class ToolHeadParametersType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public int Id { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double[] Offsets { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Dictionary<ParkOptions, double[]> ParkParameters { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double G27_P0_1_Z { get; set; }

        [JsonProperty(Required = Required.Always)]
        public char TouchSensorPort { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int TouchSensorInputNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int HozzleSafetyInputNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int HozzleSafetyCloseOutputNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int HozzleSafetyOpenOutputNum { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int[] OffsetRTD { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double[] GainRTD { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int HozzleKp { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int HozzleKi { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int HozzleKd { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int HozzleFFW { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Dictionary<WipeOptions, double[]> WipePositions { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Dictionary<WipeOptions, double> WipeFeedrates { get; set; }

        [JsonProperty(Required = Required.Always)]
        public Dictionary<WipeOptions, List<double[]>> WipeMovements { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MappingXStart { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MaxExtruderErrorMMDefault { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MaxExtruderErrorMMPrinting { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Hozzle_CTE_Num { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Hozzle_CTE_Den { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double TriggerDistance { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double[] BedXLimits { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double[] BedYLimits { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double LoadToruqeThreshold { get; set; }

        /// <summary>
        /// Starting point per toolhead defined in X,Y,Z coordiantes
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public double[] CalibrationStartPoints { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}