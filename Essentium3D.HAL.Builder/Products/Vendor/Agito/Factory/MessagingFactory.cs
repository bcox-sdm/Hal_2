using Essentium3D.Agito.Core;
using System.IO;
using Newtonsoft.Json;
using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory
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
