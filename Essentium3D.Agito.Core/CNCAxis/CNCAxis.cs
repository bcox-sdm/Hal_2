using System;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization.Formatters;
using Essentium3D.Agito.ErrorHandler;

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
            
            this.Messenger0 = messenger;
            Registers = new List<Register>();
        }


        public CNCAxis(AxisConfiguration configuration, Messenger messenger0) : base(configuration , messenger0)
        {
            Registers = new List<Register>();
        }

        public CNCAxis(AxisConfiguration configuration, Messenger messenger0, Messenger messenger1) : base(configuration, messenger0, messenger1)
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
