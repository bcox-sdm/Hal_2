using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse.Models
{
    public class RequestSetParameters
    {
        public ToolHeadId ToolheadId { get; set; } = ToolHeadId.T0;
        public char CodeChar { get; set; }
        public Register RequestRegister { get; set; }
        public int RequestValue { get; set; }
        public Register SetpointRegister { get; set; }
        public int SetpointValue { get; set; }
    }

}
