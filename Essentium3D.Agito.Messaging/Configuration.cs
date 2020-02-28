using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.ConfigurationReader;
using Essentium3D.Agito.Domain.Configuration;
namespace Essentium3D.Agito.Messaging
{
    public partial class Messenger
    {
        private const string defaultNamespace = "/Messaging/{0}";
        public void SetParameters(string configurationPropertiesFile)
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL("Essentium3D.HAL.Builder.dll", $"Essentium3D.HAL.Builder.Configuration.Vendor.Agito.Messaging.{configurationPropertiesFile}");

            IpAddress = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "IpAddress"));
            AACommControllerType = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "AACommControllerType")));
        }

        public void SetParameters(MessagingConfiguration configuration)
        {
            IpAddress = configuration.IpAddress;
            AACommControllerType = configuration.AACommControllerType;
        }
    }
}
