using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Hse.Enumerations;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models.Agito;
using Newtonsoft.Json;

using System;
using System.IO;

namespace Essentium3D.Hse.Models
{
    public sealed class ExtruderFactory : IFactory<AgitoExtruder>
    {
        public static ExtruderFactory Instance { get; } = new ExtruderFactory();

        private ExtruderFactory()
        {

        }

        /*
        public Extruder Create(string propertiesConfigurationFile, Messenger messenger)
        {
            throw new NotImplementedException();
        }
        */

        //public AgitoExtruder Create<T>(string settings, Messenger messenger) where T : AxisConfiguration
        //{
        //    var configuration = AxisConfiguration.Load(settings) as T;

        //    Enum.TryParse(configuration.CNCName, out HSE_AxisID id);

        //    return new AgitoExtruder(configuration, messenger, id);
        //}

        public AgitoExtruder Create(string configurationPropertiesFile, Messenger messenger)
        {
            AxisConfiguration configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));


            Enum.TryParse(configuration.CNCName, out AxisId id);

            return new AgitoExtruder(configuration, messenger, id);
        }
    }
}
