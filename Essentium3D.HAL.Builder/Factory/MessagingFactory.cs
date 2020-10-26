using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Corner;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using System.IO;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Factory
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
