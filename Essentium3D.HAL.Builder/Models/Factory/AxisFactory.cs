using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Interfaces;

using Newtonsoft.Json;

using System.IO;

namespace Essentium3D.HAL.Builder.Models
{
    public sealed class AxisFactory : IFactory<Axis>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}"; //TODO: remove once tested

        public static AxisFactory Instance { get;} = new AxisFactory();

        private AxisFactory()
        {

        }

        public Axis Create(string configurationPropertiesFile, Messenger messenger)
        {
            var configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));

            return new Axis(configuration, messenger);
        }

    }
}
