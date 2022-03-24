using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;

using Newtonsoft.Json;

using System.IO;

namespace Essentium3D.HAL.Builder.Models
{
    public class MessagingFactory
    {
        #region Singleton
        private static MessagingFactory instance = null;
        private static object padlock = new object();
        MessagingFactory()
        {

        }

        public static MessagingFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new MessagingFactory();
                    }
                }
                return instance;
            }
        }
        #endregion

        public Messenger Create(string configurationPropertiesFile)
        {

            MessagingConfiguration configuration = JsonConvert.DeserializeObject<MessagingConfiguration>(File.ReadAllText(configurationPropertiesFile));

            return new Messenger(configuration);
        }
    }
}
