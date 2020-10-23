using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class ToolheadFactory
    {
        private const string defaultXmlFileNamespace = "/Toolhead/{0}";
        #region Singleton
        private static ToolheadFactory instance = null;
        private static object padlock = new object();
        ToolheadFactory()
        {

        }

        public static ToolheadFactory Instance
        {
            get
            {
                lock (padlock)
                {
                    if (instance == null)
                    {
                        instance = new ToolheadFactory();
                    }
                }
                return instance;
            }
        }
        #endregion

        public ToolHead Create(List<MainAxis> axes, Extruder extruder, Heater heater, string configurationPropertiesFile)
        {

            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");

            InitialValuesToolHeadConfiguration toolheadConfig = new InitialValuesToolHeadConfiguration
            {
                Id = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Id"))),
                Offset_X = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Offsets/X"))),
                Offset_Y = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Offsets/Y"))),
                Offset_Z = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Offsets/Z"))),
                Offset_H = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Offsets/H"))),
                Park_X = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Park/X"))),
                Park_Y = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Park/Y"))),
                Park_Z = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Park/Z"))),
                Park_E = double.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "Park/E"))),
                TouchSensorPort = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "TouchSensor/Port"))[0],
                TouchSensorInputNum = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "TouchSensor/Input"))),
                HozzleSafetyInputNum = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "HozzleSafety/Input"))),
                HozzleSafetyOutputNum = int.Parse(ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, XMLFileNamespaces.TOOLHEAD.Replace("{0}", "HozzleSafety/Output"))),
            };
            return new ToolHead(axes, extruder, heater, toolheadConfig);
        }

    public ToolHead Create(List<MainAxis> axes, Extruder extruder, Heater heater, HSE_ToolHeadID id, SlowPWM partFan, IDigitalInput touchSensor, IDigitalInput hSafetyStatus, IDigitalOutput hSafetyRelay) 
        {

            return new ToolHead(axes, extruder, heater, id, partFan, touchSensor, hSafetyStatus, hSafetyRelay);
        }
    }
}
