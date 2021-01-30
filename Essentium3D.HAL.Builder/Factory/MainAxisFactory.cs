using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System.IO;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class MainAxisFactory : IFactory<AgitoMainAxis>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}"; //TODO: remove once tested
        #region Singleton
        private static MainAxisFactory instance = new MainAxisFactory();
        static MainAxisFactory()
        {
        }
        private MainAxisFactory()
        {
        }

        public static MainAxisFactory Instance
        {
            get
            {
                return instance;
            }
            
        }
        #endregion

        public AgitoMainAxis Create(string configurationPropertiesFile, Messenger messenger)
        {
            AxisConfiguration configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));

            Enum.TryParse(configuration.CNCName, out HSE_AxisID id);

            return new AgitoMainAxis(configuration, messenger, id);
        }

    }
}
