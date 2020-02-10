using Essentium3D.HAL.Builder.Products.Abstract;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Enums;
using Essentium3D.HAL.Builder.Interfaces;
namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class ProductFactory
    {
        #region Singleton
        private static ProductFactory instance = new ProductFactory();
        static ProductFactory()
        {
        }
        private ProductFactory()
        {
        }

        public static ProductFactory Instance
        {
            get
            {
                return instance;
            }

        }
        #endregion

        public IProduct Create(ControllerType controllerType) {
            switch (controllerType)
            {
                case ControllerType.CI_Master:
                    return new SingleHeadHSE();
                case ControllerType.CI_Master_V2:
                    return new DualHeadHSE();
                case ControllerType.AG300:
                    return null;
                default:
                    return null;
            }
        
        }

    }
}
