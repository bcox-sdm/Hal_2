using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Wrapper.Axis;
using Essentium3D.Agito.Wrapper.Control;
using Essentium3D.PrinterHandler.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Essentium3D.Agito.Wrapper.Controllers
{
    public class Ci_Master : ControllerAbstract
    {

        public Ci_Master(string ipAddress) : base(ControllerIdentityContainer.CiMasterId, ipAddress)
        {
            
        }

        public override List<Base> AllAxes
        {
            get
            {
                return new List<Base>() { AxisA, AxisB, AxisC, AxisE };
            }
        }

        public override List<Base> CNCAxes
        {
            get
            {
                return new List<Base>() { AxisA, AxisB, AxisC};
            }
        }

        internal A AxisA { get; private set; }
        internal B AxisB { get; private set; }
        internal C AxisC { get; private set; }
        internal D AxisE { get; private set; }

        public override void CreatePorts()
        {
            AxisA = new A(Messenger);
            AxisB = new B(Messenger);
            AxisC = new C(Messenger);
            AxisE = new D(Messenger);
        }
    }
}
