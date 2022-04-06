using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;

using Newtonsoft.Json;

using System.IO;

namespace Essentium3D.HAL.Builder.Models
{
    public class MessagingFactory
    {
        public static MessagingFactory Instance { get;  } = new MessagingFactory();

        private MessagingFactory()
        {

        }

        public Messenger Create(string configurationPropertiesFile)
        {

            MessagingConfiguration configuration = JsonConvert.DeserializeObject<MessagingConfiguration>(File.ReadAllText(configurationPropertiesFile));

            return new Messenger(configuration);
        }
    }
}
