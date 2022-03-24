using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;

using Newtonsoft.Json;

using System;
using System.IO;

namespace Essentium3D.HAL.Builder.Models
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
