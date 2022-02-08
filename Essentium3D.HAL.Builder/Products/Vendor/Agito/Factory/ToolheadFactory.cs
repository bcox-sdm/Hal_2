using System.Collections.Generic;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.IO;
using Newtonsoft.Json;
using Essentium3D.HAL.Builder.Domain;
using Essentium3D.Agito.Core;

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

        public AgitoToolhead Create(List<Axis> axes, AgitoExtruder extruder, AgitoHeater heater, string configurationPropertiesFile)
        {
            ToolHeadParametersType toolheadConfig = ConfigurationFileManager.LoadConfigurationFile<ToolHeadParametersType>(configurationPropertiesFile);
            return new AgitoToolhead(axes, extruder, heater, toolheadConfig);
        }

    }
}
