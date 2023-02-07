using MongoDB.Bson;
using Realms;
using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Storage.Model.PrinterStatus
{
    public class LastExecutedStatus : RealmObject
    {
        [PrimaryKey]
        [MapTo("_id")]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

        [MapTo("_laststatus")]
        public int LastStatus { get; set; }

        [MapTo("_exceutiontime")]
        public DateTimeOffset ExceutionTime { get; set; }
        
    }
}
