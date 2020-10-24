using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.Agito.Core;
using System.IO;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class AxisFactory : IFactory<Axis>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}"; //TODO: remove once tested
        #region Singleton
        private static AxisFactory instance = new AxisFactory();
        static AxisFactory()
        {
        }
        private AxisFactory()
        {
        }

        public static AxisFactory Instance
        {
            get
            {
                return instance;
            }
            
        }
        #endregion

        public Axis Create(string configurationPropertiesFile, Messenger messenger)
        {
            AxisConfiguration configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));


            return new Axis(configuration, messenger);
        }

    }
}
