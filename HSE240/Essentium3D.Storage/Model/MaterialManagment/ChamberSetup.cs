// Please note : [Backlink] properties and default values are not represented
// in the schema and thus will not be part of the generated models

using System;
using System.Collections.Generic;
using Realms;
using MongoDB.Bson;

namespace Essentium3D.Storage.Model.MaterialManagment
{
    public class ChamberSetup : RealmObject
    {
        [PrimaryKey]
        [MapTo("_id")]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();
        [MapTo("_Material")]
        public Material Material { get; set; }
        [MapTo("_Description")]
        public IList<ChamberSetupParameter> Parameters { get; }
    }
}
