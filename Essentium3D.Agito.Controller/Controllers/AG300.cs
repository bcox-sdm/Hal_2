using System.Collections.Generic;
using AAComm.Shared;
using Essentium3D.Agito.Wrapper.Axis;
using Essentium3D.Agito.Wrapper.Control;
using Essentium3D.PrinterHandler.Domain.Enums;

namespace Essentium3D.Agito.Wrapper.Controllers
{
    public class AG300 : ControllerAbstract
    {
        public AG300(string ipAddress):base(5 , ipAddress)
        {

        }

        public override List<Base> AllAxes => throw new System.NotImplementedException();

        public override List<Base> CNCAxes => throw new System.NotImplementedException();

        public override void CreatePorts()
        {
            throw new System.NotImplementedException();
        }
    }
}
