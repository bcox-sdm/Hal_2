// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class ChamberSetupParameter : RealmObject
    {
        [PrimaryKey]
        [Required]
        [MapTo("_Id_Combination")]
        public string Id_Combination { get; set; }

        [Required]
        [MapTo("_Parameter")]
        public string Parameter { get; set; }

        [MapTo("_Value")]
        public double Value { get; set; }
    }
}
