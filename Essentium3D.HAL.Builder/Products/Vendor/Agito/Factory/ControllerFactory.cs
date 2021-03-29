using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Domain;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory
{
    public sealed class ControllerFactory
    {
        //private const string defaultXmlFileNamespace = "/Controller/{0}";
        #region Singleton
        private static ControllerFactory instance = new ControllerFactory();
        static ControllerFactory()
        {
        }
        private ControllerFactory()
        {
        }

        public static ControllerFactory Instance
        {
            get
            {
                return instance;
            }
            
        }
        #endregion


        public Controller Create(string configurationPropertiesFile,  List<Axis> axesList, Messenger messenger)
        {
            ControllerConfiguration configuration = ConfigurationFileManager.LoadConfigurationFile<ControllerConfiguration>(configurationPropertiesFile);

            return new Controller(configuration, messenger, axesList);
        }
    }
}
