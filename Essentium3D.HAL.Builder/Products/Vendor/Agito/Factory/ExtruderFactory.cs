using System;
using System.IO;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Newtonsoft.Json;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Enumerations;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Factory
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
