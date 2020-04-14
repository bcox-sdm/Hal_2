using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;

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

        public ToolHead Create(List<Axis> axes, Extruder extruder, Heater heater) 
        {
            return new ToolHead(axes, extruder, heater);
        }

        public ToolHead Create(string name, List<Axis> axes, Extruder extruder, Heater heater)
        {
            return new ToolHead(name, axes, extruder, heater);
        }

        //public Toolhead Create(string name, string suffix, List<Axis> axes, CNCAxis extruder, CNCAxis heater)
        //{
        //    return new Toolhead(name, suffix, axes, extruder, heater);
        //}

        public ToolHead Create(string configurationPropertiesFile, ToolheadConfiguration configuration, List<Axis> inputAxes , Extruder extruder, Heater heater)
        {
            string axisName = string.Empty;
            List<Axis> axes = new List<Axis>();
            XmlDocument configurationDocument = ConfigurationFileReader.Instance.ReadXMLFileFromDLL(XMLConfigurationParameters.CONFIGURATION_DEFAULT_DLL, $"{XMLConfigurationParameters.CONFIGURATION_ROOT_FOLDER}.{configurationPropertiesFile}");
            configuration.Name = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultXmlFileNamespace.Replace("{0}", "Name"));
            configuration.CNCSuffix = ConfigurationFileReader.Instance.GetValueFromXPath(configurationDocument, defaultXmlFileNamespace.Replace("{0}", "CNCSuffix"));
            
            

            XmlNodeList nodeList = ConfigurationFileReader.Instance.GetValuesListFromXPath(configurationDocument, defaultXmlFileNamespace.Replace("{0}", "Axes"));
            foreach (XmlNode node in nodeList)
            {
                axes.Add(inputAxes.Where(i => i.CNCName == node.InnerText.Trim()).FirstOrDefault());

            }
            return new ToolHead(axes, extruder, heater);
        }
    }
}
