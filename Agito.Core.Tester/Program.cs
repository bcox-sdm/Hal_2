using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Core.Enum;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.Agito.Core.ConsoleTester
{
    class Program
    {
        static void Main(string[] args)
        {
            MessagingConfiguration configuration = new MessagingConfiguration()
            {
                AACommControllerType = ControllerType.CI_Master,
                IpAddress = "172.1.1.101"
            };
            Messenger messenger = new Messenger(configuration);
            Axis X = new Axis(PortId.A, messenger);

            Controller controller = new Controller(messenger);
        }
    }
}
