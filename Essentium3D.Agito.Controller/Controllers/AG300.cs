using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Axis;
using System.Collections.Generic;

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
