using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;
using System.Collections.Generic;
namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        public Controller()
        {

        }
        public Controller(int type, string ipAddress)
        {
            //IpAddress = ipAddress;
            // SetMessenger(type, ipAddress);
        }

        public Controller(string configurationPropertiesFile, List<Axis> axesList)
        {
            PropertiesConfigurationFile = configurationPropertiesFile;
            AxesList = axesList;
        }

        public Controller(string configurationPropertiesFile, List<Axis> axesList, Messenger messenger)
        {
            PropertiesConfigurationFile = configurationPropertiesFile;
            AxesList = axesList;
            this.messenger = messenger;
        }

        public Controller(List<Axis> axesList, List<Register> registersList, Messenger messenger)
        {
            AxesList = axesList;
            RegistersList = registersList;
            this.messenger = messenger;
        }

        public Controller(ControllerConfiguration configuration, List<Axis> axesList, List<Register> registersList, Messenger messenger)
        {
            Order = configuration.Order;
            AxesList = axesList;
            RegistersList = registersList;
            CNC = new CNC(messenger);
            this.messenger = messenger;
        }
    }
}