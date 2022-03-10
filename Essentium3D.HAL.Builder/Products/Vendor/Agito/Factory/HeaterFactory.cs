using System;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.IO;
using Newtonsoft.Json;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Enumerations;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory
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
