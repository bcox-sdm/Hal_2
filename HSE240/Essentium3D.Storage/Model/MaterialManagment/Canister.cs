// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;
using MongoDB.Bson;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class Canister : RealmObject
    {
        [PrimaryKey]
        [MapTo("_Id")]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

        [MapTo("_Material")]
        public Material Material { get; set; }
        
        [MapTo("_Index")]
        public long Index { get; set; }

        [Required]
        [MapTo("_NameIdentification")]
        public string NameIdentification { get; set; }
    }
}
