// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class ToolHead : RealmObject
    {
        [PrimaryKey]
        [Required]
        [MapTo("_ToolHeadID")]
        public string ID { get; set; }

        [Required]
        [MapTo("_Name")]
        public string Name { get; set; }

        [Required]
        [MapTo("_Index")]
        public string Index { get; set; }

        [MapTo("_Nozzle")]
        public Nozzle Nozzle { get; set; }

        [MapTo("_Canisters")]
        public IList<Canister> Canisters { get; }
    }
}
