using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Enumerations;
//using Essentium3D.HAL.Builder.Domain.Canister;
using Newtonsoft.Json;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters.Features
{
    //TODO: Create a Parameters folder on HAL.Domain for parameters that are not Agito dependent
    public class AutofilamentFeederParametersType : IConfigParameters
    {

        [JsonProperty(Required = Required.Always)]
        public List<FeederState> FeederStates { get; set; }

        [JsonProperty(Required = Required.Always)]
        public List<string> FeederMaterials { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int MaxTimeLoadSeconds { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public int LoadPurgeTimeSeconds { get; set; }
        
        [JsonProperty(Required = Required.Always)]
        public int MaxTimeUnloadSeconds { get; set; }

        [JsonIgnore]
        public IDictionary<string, Func<IDictionary<string, object>, (string, object)>> UpgradeConverter { get; } =
        new Dictionary<string, Func<IDictionary<string, object>, (string, object)>>()
        {
        };
    }


}
