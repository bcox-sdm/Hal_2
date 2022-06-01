using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Settings;
using Newtonsoft.Json;
using System.IO;
using System;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;

namespace Essentium3D.Hse.Models
{
    public sealed class MainAxisFactory : IFactoryHse<AgitoMainAxis>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}"; //TODO: remove once tested

        public static MainAxisFactory Instance { get; } = new MainAxisFactory();

        private MainAxisFactory()
        {

        }

        //public AgitoMainAxis Create<T>(string settings, Messenger messenger) where T : AxisConfiguration
        //{
        //    var configuration = AxisConfiguration.Load(settings) as T;

        //    Enum.TryParse(configuration.CNCName, out HSE_AxisID id);

        //    return new AgitoMainAxis(configuration, messenger, id);
        //}

        public AgitoMainAxis Create(string configurationPropertiesFile, Messenger messenger)
        {
            var configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));

            Enum.TryParse(configuration.CNCName, out HSE_AxisID id);

            return new AgitoMainAxis(configuration, messenger, id);
        }

    }
}
