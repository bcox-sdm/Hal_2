using Essentium3D.HAL.Builder.Domain;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters.Features
{
    public class CanisterParametersType
    {

        [JsonProperty(Required = Required.Always)]
        public List<CanisterState> CanisterState { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> CanistertMaterial { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
        new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
        {
        };
    }


}
