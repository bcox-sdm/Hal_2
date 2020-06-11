using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Core;
using System.Collections.Generic;
namespace Essentium3D.Agito.Core
{
    /// <summary>
    /// Class <c>Controller</c> models an Agito Controller of the Centralized series. The class is a wrapper for all the agito CAN commands that NON-port related. 
    /// This class needs to aggregate a Messenger to be able to communicate with a real controller
    /// The object controller is responsable for:
    /// - CNC methods and Status
    /// - Retrieve information
    /// </summary>
    public partial class Controller
    {
        /// <summary>
        /// Initialize Controller with no messenger or axes aggregated.
        /// </summary>
        public Controller()
        {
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