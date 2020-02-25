using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.ConfigurationReader;
using Essentium3D.Agito.Domain.Configuration;
namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        private const string defaultNamespace = "/Axis/{0}";
        public void SetParameters(string configurationPropertiesFile)
        {
            
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL("Essentium3D.HAL.Builder.dll", $"Essentium3D.HAL.Builder.Configuration.Vendor.Agito.Axis.{configurationPropertiesFile}");
            
            Port = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "Port"));
            Id = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "Port"))[0];
            MaxAcceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "MaxAcceleration")));
            MaxDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "MaxDeceleration")));
            EmergencyDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "EmergencyDeceleration")));
            MaxJerk = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "MaxJerk")));
            XmlNodeList xmlNodeList = ConfigurationFileReader.Instance.GetValuesListFromXPath(configurationDocument, defaultNamespace.Replace("{0}", "UserUnits"));
            UserUnits.Numerator = int.Parse(xmlNodeList.Item(0).InnerText.Trim());
            UserUnits.Denominator = int.Parse(xmlNodeList.Item(1).InnerText.Trim());
        }

        public void SetParameters(AxisConfiguration configuration)
        {
            Port = configuration.Port;
            CNCName = configuration.CNCName;
            Id = Port[0];
            MaxAcceleration = configuration.MaxAcceleration;
            MaxDeceleration = configuration.MaxDeceleration;
            EmergencyDeceleration = configuration.EmergencyDeceleration;
            MaxJerk = configuration.MaxJerk;
            UserUnits.Numerator = configuration.UserUnitsNumerator;
            UserUnits.Denominator = configuration.UserUnitsDenominator;
        }
    }
}
