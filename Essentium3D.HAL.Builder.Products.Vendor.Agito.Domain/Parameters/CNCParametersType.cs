using Newtonsoft.Json;
using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class CNCParametersType
    {
        [JsonProperty(Required = Required.Always)] 
		 public Double PathAcceleration { get; set; }

        [JsonProperty(Required = Required.Always)] 
		 public Double PathDeceleration { get; set; }

        [JsonProperty(Required = Required.Always)] 
		 public Double PathJerk { get; set; }

        [JsonProperty(Required = Required.Always)] 
		 public Double VerticalAcceleration { get; set; }

        [JsonProperty(Required = Required.Always)] 
		 public Double VerticalDeceleration { get; set; }

        [JsonProperty(Required = Required.Always)] 
		 public Double VerticalJerk { get; set; }

        [JsonProperty(Required = Required.Always)] 
		 public Double HomingXYSpeed { get; set; }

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
        public double G27Speed { get; set; }
    }
}
