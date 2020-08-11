using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Agito.Domain;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.HSE_Components;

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

        public Heater Create(string configurationPropertiesFile, Messenger axisMessenger, Messenger cncMessenger)
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");
            AxisConfiguration configuration = new AxisConfiguration()
            {
                Port = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "Port")),
                CNCName = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "CNCName")),
                MaxAcceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxAcceleration"))),
                MaxDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxDeceleration"))),
                EmergencyDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "EmergencyDeceleration"))),
                MaxJerk = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxJerk"))),
                UserUnitsNumerator = Convert.ToInt32(Convert.ToDecimal(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "UserUnits/Numerator")))),
                UserUnitsDenominator = Convert.ToInt32(Convert.ToDecimal(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "UserUnits/Denominator")))),
                HomePosition = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "HomePosition"))),
                MaxPositionLimit = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "PositionLimits/Max"))),
                MinPositionLimit = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "PositionLimits/Min")))
            };

            Enum.TryParse(configuration.CNCName, out HSE_HeaterID id);

            return new Heater(configuration, axisMessenger, cncMessenger, id);
        }
    }
}
