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
using System.IO;
using Newtonsoft.Json;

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
            InitialValuesToolHeadConfiguration toolheadConfig = JsonConvert.DeserializeObject<InitialValuesToolHeadConfiguration>(File.ReadAllText(configurationPropertiesFile));
            return new ToolHead(axes, extruder, heater, toolheadConfig);
        }

    }
}
