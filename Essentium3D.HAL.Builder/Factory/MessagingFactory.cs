using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Messaging;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
namespace Essentium3D.HAL.Builder.Factory
{
    public class MessagingFactory
    {
        private const string defaultXmlFileNamespace = "/Messaging/{0}";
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
        public Messenger Create(string propertiesConfigurationFile)
        {
            return new Messenger(propertiesConfigurationFile);
        }

        public Messenger Create(string configurationPropertiesFile, MessagingConfiguration configuration)
        {

            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");

            configuration.IpAddress = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.MESSAGING.Replace("{0}", "IpAddress"));
            configuration.AACommControllerType = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.MESSAGING.Replace("{0}", "AACommControllerType")));

            return new Messenger(configuration);
        }
    }
}
