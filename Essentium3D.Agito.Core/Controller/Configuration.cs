using Essentium3D.ConfigurationReader;
using System.Xml;

namespace Essentium3D.Agito.Core
{
    public partial class Controller
    {
        private const string defaultNamespace = "/Controller/{0}";

        public void SetParameters(string configurationPropertiesFile)
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL("Essentium3D.HAL.Builder.dll", $"Essentium3D.HAL.Builder.Configuration.Vendor.Agito.Controller.{configurationPropertiesFile}");
            AACommControllerType = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "AACommControllerType")));
        }
    }
}
