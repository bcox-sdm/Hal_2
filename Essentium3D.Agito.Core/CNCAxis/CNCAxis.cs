using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Messaging;
using Essentium3D.Agito.Domain.Configuration;
namespace Essentium3D.Agito.Core
{
    public partial class CNCAxis : Axis
    {
        public List<Register> Registers { get; set; }
        public CNCAxis()
        {
            
            Registers = new List<Register>();
        }

        public CNCAxis(Messenger messenger)
        {
            
            this.messenger = messenger;
            Registers = new List<Register>();
        }


        public CNCAxis(AxisConfiguration configuration, Messenger messenger) : base(configuration , messenger)
        {
            Registers = new List<Register>();
        }

        public CNCAxis(AxisConfiguration configuration, Messenger messenger, Messenger cncMessenger) : base(configuration, messenger, cncMessenger)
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
