using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
//using Essentium3D.HAL.Builder.Wrapper;
using Essentium3D.Agito.Domain;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.Agito.Domain.Configuration;
using System.Xml;
using Essentium3D.Agito.Core;
using System.IO;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Factory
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


        public Controller Create(string configurationPropertiesFile,  List<Axis> axesList, List<Register> registersList, Messenger messenger)
        {
            ControllerConfiguration configuration = JsonConvert.DeserializeObject<ControllerConfiguration>(File.ReadAllText(configurationPropertiesFile));

            return new Controller(configuration, messenger, axesList, registersList);
        }
    }
}
