using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
namespace Essentium3D.Agito.Core
{
    public partial class CNCAxis : Axis
    {
        public List<Register> Registers { get; set; }
        public CNCAxis()
        {
            Registers = new List<Register>();
        }

        public Register GetRegisterByName(string name)
        {
            return Registers.Where(r => r.Name == name).FirstOrDefault();
        }

        public Register GetRegisterByName(string name, string suffix)
        {
            string registerName = string.Format("{0}{1}", name, suffix);
            return Registers.Where(r => r.Name == registerName).FirstOrDefault();
        }
    }
}
