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
        public Dictionary<string, double> Bed { get; set; } = new Dictionary<string, double>();
        public List<HeadSetup> Heads { get; set; } = new List<HeadSetup>();
    }

    public class HeadSetup
    {
        public string Material { get; set; }
        public string Nozzle { get; set; }
        public Dictionary<string, double> Parameters { get; set; } = new Dictionary<string, double>();
    }
}
