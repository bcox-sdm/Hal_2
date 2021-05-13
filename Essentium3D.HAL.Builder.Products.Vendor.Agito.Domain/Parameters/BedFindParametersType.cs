using Essentium3D.Agito.Domain.Interfaces;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class BedFindParametersType : IConfigParameters
    {
        [JsonProperty(Required = Required.Always)]
        public double RoughTouch_X_Pos { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double RoughTouch_Y_Pos { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double RoughTouch_Z_Pos { get; set; }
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
        public double MaxZOffsetLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MaxPhaseLimit { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MappingGridStartY { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MappingGridStartZShort { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double MappingGridStartZTall { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double IncrementX { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double IncrementY { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int[] GridN { get; set; }

        [JsonProperty(Required = Required.Always)]
        public double ZTopoDisipationPos { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double RoughTouchMinZ { get; set; }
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

        [JsonProperty(Required = Required.Always)]
        public List<double[]> BedMapResultsH0 { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<double[]> BedMapResultsH1 { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
            new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
            {
            };
    }
}