// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;
using MongoDB.Bson;

namespace Essentium3D.Storage.Model
{
    public class PrinterModel : RealmObject
    {
        [PrimaryKey]
        [MapTo("_id")]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

        [Required]
        public string Name { get; set; }

        [MapTo("_Nozzles")]
        public IList<Nozzle> Nozzles { get; }
    }
}
