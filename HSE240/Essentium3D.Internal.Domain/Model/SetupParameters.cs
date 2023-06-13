using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Internal.Domain.Model
{
    /// <summary>
    /// Contains the parameters needed for machine setup
    /// </summary>
    public class SetupParameters
    {
        public Dictionary<string, double> Chamber { get; set; } = new Dictionary<string, double>();
        public BedSetup Bed { get; set; } = new BedSetup();
        [JsonIgnore]
        public List<HeadSetup> Heads { get; set; } = new List<HeadSetup>();
        [JsonIgnore]
        public bool HadSetup  =>  Heads.Count > 0 || Bed.Parameters.Count>0 || Heads.Count>0;
        [JsonIgnore]
        public bool isHeadsConfigured => Heads.Count > 0;
        [JsonIgnore]
        public bool isBedConfigured => Bed.Parameters.Count > 0;
        [JsonIgnore]
        public bool isChamberrConfigured => Chamber.Count > 0;
    }

    public class BedSetup
    {
        public string BedType { get; set; }
        public Dictionary<string, double> Parameters { get; set; } = new Dictionary<string, double>();
    }

    public class HeadSetup
    {
        public string Material { get; set; }
        public string Nozzle { get; set; }
        public Dictionary<string, double> Parameters { get; set; } = new Dictionary<string, double>();
    }

    public class SetupParametersGCode
    {
        public Dictionary<string, double> Chamber { get; set; } = new Dictionary<string, double>();
        public Dictionary<string, double> Bed { get; set; } = new Dictionary<string, double>();
        public List<HeadSetup> Heads { get; set; } = new List<HeadSetup>();
    }
}
