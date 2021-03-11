using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all the parameters that only Technical users modify. Parameters that change machine to machine from the same product.
    /// </summary>
    public class MachineParametersType
    {
        [JsonProperty(Required = Required.Always)] 
		 public double PhaseZ2 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double PhaseZ3 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double ZHomePosition { get; set; }
        [JsonProperty(Required = Required.Always)]
        public double ZHomeSpeed { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool SkipSyncedZHome { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double ZMinLimit { get;  set; }
        [JsonProperty(Required = Required.Always)] 
		 public double ZMaxLimit { get;  set; }
        [JsonProperty(Required = Required.Always)] 
		 public double TouchFastSpeed { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double TouchLowSpeed { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double TriggerDistance_T0 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double TriggerDistance_T1 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int ToolHeadSafeDistance { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double FullBedMaxLimit_X0 { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double FullBedMinLimit_X1 { get; set; }
    }
}
