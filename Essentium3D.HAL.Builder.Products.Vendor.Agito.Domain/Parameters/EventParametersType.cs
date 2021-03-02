using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class EventParametersType
    {
        [JsonProperty(Required = Required.Always)] 
		 public int EventRefreshPeriod { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int TimeOut_ResetAxis { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public double TimeOut_Desync { get; set; }
        [JsonProperty(Required = Required.Always)]
        public bool EnableVersionCheck { get; set; }
        public double TimeOut_Commutation { get; set; }
    }
}
