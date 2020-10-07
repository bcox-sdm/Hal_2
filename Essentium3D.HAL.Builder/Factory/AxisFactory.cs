using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.Agito.Core;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class AxisFactory : IFactory<Axis>
    {
        private const string defaultXmlFileNamespace = "/Axis/{0}"; //TODO: remove once tested
        #region Singleton
        private static AxisFactory instance = new AxisFactory();
        static AxisFactory()
        {
        }
        private AxisFactory()
        {
        }

        public static AxisFactory Instance
        {
            get
            {
                return instance;
            }
            
        }
        #endregion

        public Axis Create(string configurationPropertiesFile, Messenger messenger)
        {
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");
            AxisConfiguration configuration = new AxisConfiguration
            {
                Port = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "Port")),
                CNCName = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "CNCName")),
                MaxAcceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxAcceleration"))),
                MaxDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxDeceleration"))),
                EmergencyDeceleration = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "EmergencyDeceleration"))),
                MaxJerk = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "MaxJerk"))),
                UserUnitsNumerator = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "UserUnits/Numerator"))),
                UserUnitsDenominator = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "UserUnits/Denominator"))),
                HomePosition = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "HomePosition"))),
                MaxPositionLimit = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "PositionLimits/Max"))),
                MinPositionLimit = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.AXIS.Replace("{0}", "PositionLimits/Min"))),
            };


            return new Axis(configuration, messenger);
        }

    }
}
