using Essentium3D.Agito.Domain;

namespace Essentium3D.Hse.Models
{
    public class RequestSetParametersBase
    {
        public int ToolheadId { get; set; } = 0; 
        public char CodeChar { get; set; }
        public bool Blocking { get; set; } = false;
        public Register RequestRegister { get; set; }
        public int RequestValue { get; set; }
        public Register SetpointRegister { get; set; }
        public int SetpointValue { get; set; }
    }

}
