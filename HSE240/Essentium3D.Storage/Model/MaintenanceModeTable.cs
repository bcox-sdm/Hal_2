using MongoDB.Bson;
using Realms;
using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Storage.Model
{
    public class MaintenanceModeTable : RealmObject
    {
        [PrimaryKey]
        [MapTo("_id")]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

        [MapTo("_ModeId")]
        public int MaintenanceModeId { get; set; }

        [MapTo("_PosX")]
        public double PosX { get; set; }
        [MapTo("_PosY")]
        public double PosY { get; set; }
        [MapTo("_PosZ")]
        public double PosZ { get; set; }
    }
}
