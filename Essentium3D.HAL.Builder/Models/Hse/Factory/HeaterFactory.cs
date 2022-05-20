using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Enumerations;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Agito.Core;
using Newtonsoft.Json;
using System.IO;
using System;

namespace Essentium3D.HAL.Builder.Models
{
    public sealed class HeaterFactory : IFactory<AgitoHeater>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}";

        public static HeaterFactory Instance { get;  } = new HeaterFactory();

        private HeaterFactory()
        {

        }

        //public AgitoHeater Create<T>(string file, Messenger axisMessenger, Messenger cncMessenger) where T : AxisConfiguration
        //{
        //    var configuration = AxisConfiguration.Load(file) as T;

        //    Enum.TryParse(configuration.CNCName, out HSE_HeaterID id);

        //    return new AgitoHeater(configuration, axisMessenger, cncMessenger, id);
        //}

        public AgitoHeater Create(string propertiesConfigurationFile, Messenger messenger)
        {
            throw new NotImplementedException();
        }

        public AgitoHeater Create(string configurationPropertiesFile, Messenger axisMessenger, Messenger cncMessenger)
        {
            var configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));

            Enum.TryParse(configuration.CNCName, out HSE_HeaterID id);

            return new AgitoHeater(configuration, axisMessenger, cncMessenger, id);
        }
    }
}
