using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class ProductParametersType
    {
        /// <summary>
        /// Wait time after starting Z home to start XY home
        /// </summary>
        [JsonProperty(Required = Required.Always)] 
		 public int HomeWaitZ { get; set; }
        /// <summary>
        /// Number of segments that could be stored during conversion
        /// </summary>
        [JsonProperty(Required = Required.Always)] 
		 public int ComputerBufferSize { get;  set; }
        [JsonProperty(Required = Required.Always)] 
		 public string DefaultTextEditor { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int? StreamBufferSize { get; set; }
        [JsonProperty(Required = Required.Always)] 
		 public int StatusRefreshPeriod { get; set; }
    }
}
