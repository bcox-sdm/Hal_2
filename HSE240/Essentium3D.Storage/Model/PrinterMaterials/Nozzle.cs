// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;

namespace Essentium3D.Storage.Model
{
    public class Nozzle : RealmObject
    {
        [PrimaryKey]
        [Required]
        [MapTo("_id")]
        public string Id { get; set; }

        [Required]
        public string Name { get; set; }

        [MapTo("_Canisters")]
        public IList<Canister> Canisters { get; }

        public long ToolHeadID { get; set; }
    }
}
