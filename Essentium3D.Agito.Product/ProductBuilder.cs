using Essentium3D.Archimedes;
using Essentium3D.HAL.Builder.Factory;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.Agito;
using Essentium3D.Agito.Core.Enum;

namespace Essentium3D.Agito.Product
{
    /// <summary>
    /// Auxiliary class used to create products and test the Agito wrapper
    /// </summary>
    public class ProductBuilder
    {
        /// <summary>
        /// Method use in Argus and Console Tester to create a Single Head Product
        /// </summary>
        /// <returns></returns>
        public ArchimedesWrapper BuildSingleHeadHSE()
        {
            var singleHeadHSE = ProductFactory.Instance.Create(ControllerType.CI_Master) as SingleHeadHSE;
            return new ArchimedesWrapper(singleHeadHSE);
        }

        /// <summary>
        /// Method use in Argus and Console Tester to create a Single Head Product
        /// </summary>
        /// <returns></returns>
        public ArchimedesWrapper BuildDualHeadHSE()
        {
            var dualHeadHse = ProductFactory.Instance.Create(ControllerType.CI_Master) as DualHeadHSE;
            return new ArchimedesWrapper(dualHeadHse);
        }
    }
}
