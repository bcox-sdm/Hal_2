// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;
using MongoDB.Bson;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class BedSetup : RealmObject
    {
        [PrimaryKey]
        [MapTo("_id")]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
        [MapTo("_Material")]
        public Material Material { get; set; }

        [Required]
        [MapTo("_Name")]
        public string Name { get; set; }

        [Required]
        [MapTo("_Description")]
        public string Description { get; set; }
        [MapTo("_Parameters")]
        public IList<BedSetupPArameter> Parameters { get; }
        [MapTo("_BedType")]
        public BedType BedType { get; set; }
    }
}
