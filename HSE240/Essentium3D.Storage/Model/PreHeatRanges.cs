using MongoDB.Bson;
using Realms;
using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Storage.Model
{
    public class PreHeatRanges: RealmObject
    {
        [PrimaryKey]
        [MapTo("_id")]
        public ObjectId Id { get; set; } = ObjectId.GenerateNewId();

        [MapTo("_MinTemperature")]
        public double MinTemperature { get; set; }

        [MapTo("_MaxTemperature")]
        public double MaxTemperature { get; set; }

        [MapTo("_PreHeatTime")]
        public double PreHeatTime { get; set; }

        [MapTo("_OpenDoorMultiplier")]
        public double OpenDoorMultiplier { get; set; }
    }
}
