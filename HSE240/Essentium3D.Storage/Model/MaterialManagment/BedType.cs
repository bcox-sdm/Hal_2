// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class BedType : RealmObject
    {
        [PrimaryKey]
        [Required]
        [MapTo("_Type")]
        public string Type { get; set; }

        [Required]
        [MapTo("_Description")]
        public string Description { get; set; }
    }
}
