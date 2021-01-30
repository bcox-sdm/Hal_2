using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.ConfigurationReader;
using Essentium3D.HAL.Builder.Configuration;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Newtonsoft.Json;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class ExtruderFactory : IFactory<AgitoExtruder>
    {
        #region Singleton
        private static ExtruderFactory instance = new ExtruderFactory();
        static ExtruderFactory()
        {
        }
        private ExtruderFactory()
        {
        }

        public static ExtruderFactory Instance
        {
            get
            {
                return instance;
            }

        }
        #endregion

        /*
        public Extruder Create(string propertiesConfigurationFile, Messenger messenger)
        {
            throw new NotImplementedException();
        }
        */
        public AgitoExtruder Create(string configurationPropertiesFile, Messenger messenger)
        {
            AxisConfiguration configuration = JsonConvert.DeserializeObject<AxisConfiguration>(File.ReadAllText(configurationPropertiesFile));


            Enum.TryParse(configuration.CNCName, out HSE_AxisID id);

            return new AgitoExtruder(configuration, messenger, id);
        }
    }
}
