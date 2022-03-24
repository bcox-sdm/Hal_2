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
