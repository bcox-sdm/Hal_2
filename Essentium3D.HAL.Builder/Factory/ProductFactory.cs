using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using System;

namespace Essentium3D.HAL.Builder.Factory
{
    public sealed class ProductFactory
    {
        #region Singleton
        private static ProductFactory instance = new ProductFactory();
        static ProductFactory()
        {
        }

        public SingleHeadHSE Create(object cI_Master)
        {
            throw new NotImplementedException();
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

        public IProduct Create(int headCount) {
            switch (headCount)
            {
                case 1:
                    return new SingleHeadHSE();
                case 2:
                    return new DualHeadHSE();
                default:
                    return null;
            }
        
        }
    }
}
