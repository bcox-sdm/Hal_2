using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Data;

using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    public sealed class ControllerFactory
    {
        //private const string defaultXmlFileNamespace = "/Controller/{0}";

        public static ControllerFactory Instance { get;  } = new ControllerFactory();
        
        private ControllerFactory()
        {
        
        }

        public Controller Create(string configurationPropertiesFile, List<Axis> axesList, Messenger messenger)
        {
            ControllerConfiguration configuration = ConfigurationFileManagerHse.LoadConfigurationFile<ControllerConfiguration>(configurationPropertiesFile);

            return new Controller(configuration, messenger, axesList);
        }
    }
}
