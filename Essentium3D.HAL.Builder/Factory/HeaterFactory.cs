using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Core;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using System.IO;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class HeaterFactory : IFactory<AgitoHeater>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}";
        #region Singleton

        private static HeaterFactory instance = new HeaterFactory();
        static HeaterFactory()
        {
        }
        private HeaterFactory()
        {
        }

        public static HeaterFactory Instance
        {
            get
            {
                return instance;
            }

        }
        #endregion
        public AgitoHeater Create(string propertiesConfigurationFile, Messenger messenger)
        {
            throw new NotImplementedException();
        }

        public AgitoHeater Create(string configurationPropertiesFile, Messenger axisMessenger, Messenger cncMessenger)
        {
            AxisConfiguration configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));

            Enum.TryParse(configuration.CNCName, out HSE_HeaterID id);

            return new AgitoHeater(configuration, axisMessenger, cncMessenger, id);
        }
    }
}
