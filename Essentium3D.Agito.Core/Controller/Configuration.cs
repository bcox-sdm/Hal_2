using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.ConfigurationReader;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        private const string defaultNamespace = "/Controller/{0}";

        public void SetParameters(string configurationPropertiesFile)
        {

            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL("Essentium3D.HAL.Builder.dll", $"Essentium3D.HAL.Builder.Configuration.Vendor.Agito.Controller.{configurationPropertiesFile}");
            IpAddress = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "IpAddress"));
            AACommControllerType = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "AACommControllerType")));
           
        }
    }
}
