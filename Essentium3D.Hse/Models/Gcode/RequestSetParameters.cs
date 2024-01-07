using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Models
{
    public class RequestSetParameters
    {
        public ToolHeadId ToolheadId { get; set; } = ToolHeadId.T0; //TODO: Change to Int
        public char CodeChar { get; set; }
        public bool Blocking { get; set; } = false;
        public Register RequestRegister { get; set; }
        public int RequestValue { get; set; }
        public Register SetpointRegister { get; set; }
        public int SetpointValue { get; set; }
        public IStatusItem<bool> RequestMonitor { get; set; } 
        public IStatusItem<double> SetpointMonitor { get; set; }
    }

}
