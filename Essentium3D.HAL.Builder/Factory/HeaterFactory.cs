using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Messaging;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class HeaterFactory : IFactory<Heater>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}";
        #region Singleton

        private static HeaterFactory instance = new HeaterFactory();
        static HeaterFactory()
        {
        }
        private HeaterFactory()
        {
        }

        public static HeaterFactory Instance
        {
            get
            {
                return instance;
            }

        }
        #endregion
        public Heater Create(string propertiesConfigurationFile, Messenger messenger)
        {
            throw new NotImplementedException();
        }

        public Heater Create(string configurationPropertiesFile, AxisConfiguration configuration, Messenger messenger)
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");

            configuration.Port = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "Port"));
            configuration.CNCName = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "CNCName"));
            configuration.MaxAcceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxAcceleration")));
            configuration.MaxDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxDeceleration")));
            configuration.EmergencyDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "EmergencyDeceleration")));
            configuration.MaxJerk = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxJerk")));

            configuration.UserUnitsNumerator = Convert.ToInt32(Convert.ToDecimal(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "UserUnits/Numerator"))));
            configuration.UserUnitsDenominator = Convert.ToInt32(Convert.ToDecimal(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "UserUnits/Denominator"))));

            return new Heater(configuration, messenger);
        }

        public Heater Create(string configurationPropertiesFile, AxisConfiguration configuration, Messenger primaryMessenger, Messenger secondaryMessenger)
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");

            configuration.Port = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "Port"));
            configuration.CNCName = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "CNCName"));
            configuration.MaxAcceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxAcceleration")));
            configuration.MaxDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxDeceleration")));
            configuration.EmergencyDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "EmergencyDeceleration")));
            configuration.MaxJerk = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxJerk")));

            return new Heater(configuration, primaryMessenger, secondaryMessenger);
        }
    }
}
