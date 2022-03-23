using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Models;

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

        public Version MinFwVersion => Is240Product ? HSEVersions240.MIN_FW_VERSION : HSEVersions280.MIN_FW_VERSION;

        public Version MinUpVersion => Is240Product ? HSEVersions240.MIN_UP_VERSION : HSEVersions280.MIN_UP_VERSION;

        public Registers240 Registers240 { get; } = new Registers240();
        
        public Registers280 Registers280 { get; } = new Registers280();

        public RegistersCommon101 Registers101 { get; } = new RegistersCommon101();
        
        public RegistersCommon103 Registers103 { get; } = new RegistersCommon103();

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
            var firmwareVersion280 = HSEVersions280.MIN_FW_VERSION;
            var firmwareVersion240 = HSEVersions240.MIN_FW_VERSION;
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
