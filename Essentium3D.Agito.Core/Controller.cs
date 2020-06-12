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

        public Controller(Messenger messenger)
        {
            this.messenger = messenger;
            CNC = new CNC(messenger);
        }


        public Controller(Messenger messenger, List<Axis> axesList) : this(messenger)
        {
            AxesList = axesList;
        }

        public Controller(Messenger messenger, List<Axis> axesList, List<Register> registersList) : this(messenger, axesList)
        {
            RegistersList = registersList;
        }

        public Controller(string configurationPropertiesFile, Messenger messenger, List<Axis> axesList) : this(messenger, axesList) 
        {
            PropertiesConfigurationFile = configurationPropertiesFile;
        }

        public Controller(ControllerConfiguration configuration, Messenger messenger, List<Axis> axesList, List<Register> registersList) : this(messenger, axesList, registersList)
        {
            Order = configuration.Order;
        }
    }
}