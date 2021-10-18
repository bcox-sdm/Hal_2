using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class SyncBedConfig : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public double PhaseZ2 { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double PhaseZ3 { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double BedLevelingErrorLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MaxBedLevelingIterations { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double BedLevelingZSpeed { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double BedLevelingXYSpeed { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double BedLevelingZSafeDistance { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MaxPhaseLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MappingMinZ { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int ErrMapStartIndexT0 { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int ErrMapStartIndexT1 { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double BedLevelMinZ { get; set; }
		[JsonProperty(Required = Required.Always)]
        public float[] z1ScrewCrdnts { get; set; }

        [JsonProperty(Required = Required.Always)]
        public float[] z2ScrewCrdnts { get; set; }

        [JsonProperty(Required = Required.Always)]
        public float[] z3ScrewCrdnts { get; set; }

        [JsonProperty(Required = Required.Always)]
        public float[] h0inScrewCrdnts { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<float[]> BedLevelPoints { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<double[]> BedLevelResults { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}