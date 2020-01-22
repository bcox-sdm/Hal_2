using AAComm.Services;
using AAComm.Shared;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.ErrorHandler.Connection;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Essentium3D.Agito.Messaging;
namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        public Controller(int type, string ipAddress)
        {
            //IpAddress = ipAddress;
            // SetMessenger(type, ipAddress);
        }

        public Controller(string configurationPropertiesFile, List<Axis> axesList)
        {
            PropertiesConfigurationFile = configurationPropertiesFile;
            AxesList = axesList;
            SetParameters(configurationPropertiesFile);
        }

        public Controller(string configurationPropertiesFile, List<Axis> axesList, Messenger messenger)
        {
            PropertiesConfigurationFile = configurationPropertiesFile;
            AxesList = axesList;
            //SetParameters(configurationPropertiesFile);
            this.messenger = messenger;
        }
    }
}