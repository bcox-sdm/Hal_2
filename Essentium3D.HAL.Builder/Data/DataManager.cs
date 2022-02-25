using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_280i.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Data
{
    public class DataManager
    {
        #region Members

        private HseProduct _product;

        #endregion Members

        #region Properties

        public static DataManager Instance { get; } = new DataManager();
        
        public bool Is240Product => _product is Hse240Product ? true : false;

        public List<Controller> Controllers => Product.Controllers;

        private HseProduct Product => GetProductOrThrow();

        #endregion Properties

        #region Constructor

        private DataManager()
        {

        }

        #endregion Constructor

        #region Methods

        public T Setup<T>(HseProduct product) where T : HseProduct
        {
            _product = product ?? throw new Exception($"Encountered invalid product. Cannot setup data manager.");

            return product as T;
        }

        public List<int> CompareFirmwareVersions()
        {
            var firmwareVersion280 = Products.Vendor.Agito.HSE_280i.Configuration.HSEVersions.MIN_FW_VERSION;
            var firmwareVersion240 = Products.Vendor.Agito.HSE_240.Configuration.HSEVersions.MIN_FW_VERSION;
            var minFirmwareVersion = Is240Product ? firmwareVersion240 : firmwareVersion280;
            var versions = new List<int>();

            foreach (var controller in Controllers)
            {
                var currentVersion = controller.FirmwareVersion;

                versions.Add(currentVersion.CompareTo(minFirmwareVersion));
            }

            return versions;
        }

        private HseProduct GetProductOrThrow()
        {
            return _product ?? throw new Exception($"Encountered invalid product. Cannot setup data manager.");
        }

        #endregion Methods
    }
}
