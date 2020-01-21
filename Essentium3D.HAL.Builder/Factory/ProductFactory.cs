using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Products.Abstract;
using Essentium3D.HAL.Builder.Products;
using Essentium3D.HAL.Builder.Factory.Interfaces;
using Essentium3D.HAL.Builder.Wrapper;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Enum;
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

        public Product Create(ControllerType controllerType) {
            switch (controllerType)
            {
                case ControllerType.CI_Master:
                    return new SingleHeadHSE();
                case ControllerType.CI_Master_V2:
                    return null;
                case ControllerType.AG300:
                    return null;
                default:
                    return null;
            }
        
        }

    }
}
