using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.IO;
using Newtonsoft.Json;
using Essentium3D.HAL.Builder.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory
{
    public sealed class ToolheadFactory
    {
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

        public AgitoToolhead280 Create280(List<AgitoMainAxis> axes, AgitoExtruder extruder, AgitoHeater heater, string configurationPropertiesFile)
        {
            var toolheadConfig = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>(configurationPropertiesFile);

            return new AgitoToolhead280(axes, extruder, heater, toolheadConfig);
        }

        public AgitoToolhead240 Create240(List<AgitoMainAxis> axes, AgitoExtruder extruder, AgitoHeater heater, string configurationPropertiesFile)
        {
            var toolheadConfig = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>(configurationPropertiesFile);

            return new AgitoToolhead240(axes, extruder, heater, toolheadConfig);
        }
    }
}
