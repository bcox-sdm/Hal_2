using Essentium.Converter;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public sealed class GNodeCommandConverterFactory
    {

        #region Singleton
        private static GNodeCommandConverterFactory instance = new GNodeCommandConverterFactory();
        static GNodeCommandConverterFactory()
        {
        }
        private GNodeCommandConverterFactory()
        {
        }

        public static GNodeCommandConverterFactory Instance
        {
            get
            {
                return instance;
            }

        }
        #endregion

        public IGnodeConverter Create(Gnode node, IProduct product)
        {
            switch (product)
            {
                case SingleHeadHSE s:
                    switch (node.Command)
                    {
                        case 'G':
                            return new GCommand(node,product);
                        case 'M':
                            return new MCommand(node, product);
                        case 'S':
                            return new SCommand(node, product);
                        case 'T':
                            return new TCommand(node, product);
                    }
                    break;

            }
            return null;
        }
    }
}
