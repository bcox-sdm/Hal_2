using Newtonsoft.Json;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class ToolHeadParametersType
    {
        [JsonProperty(Required = Required.Always)] 
		 public int Id { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Offset_X { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Offset_Y { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Offset_Z { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Offset_H { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Park_X { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Park_Y { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double Park_XY_Speed { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Park_Z_Position { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double Park_Z_Distance { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double Park_Z_Speed { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double Park_E { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public char TouchSensorPort { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int TouchSensorInputNum { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int HozzleSafetyInputNum { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int HozzleSafetyOutputNum { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int HozzleSafetyOpenOutputNum { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int OffsetRTD_101 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double GainRTD_101 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int OffsetRTD_103 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double GainRTD_103 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int HozzleKp {get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int HozzleKi { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int HozzleKd { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int HozzleFFW { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double[] WipePosition { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double WipeFeedrate { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public List<double[]> WipeMoves { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double MappingXStart { get; set; }

    }
}
