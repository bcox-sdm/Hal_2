using Essentium.Converter;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Products.Vendor.Agito; 

namespace Essentium3D.HAL.Builder.Factory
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
                case DualHeadHSE d:
                    switch (node.Command)
                    {
                        case 'G':
                            return new Products.Vendor.Agito.GnodeToSegments.GNodeCommand.DualHeadGNodeCommand.GCommand(node, product);
                        case 'M':
                            return new Products.Vendor.Agito.GnodeToSegments.GNodeCommand.DualHeadGNodeCommand.MCommand(node, product);
                        case 'S':
                            return new Products.Vendor.Agito.GnodeToSegments.GNodeCommand.DualHeadGNodeCommand.SCommand(node, product);
                        case 'T':
                            return new Products.Vendor.Agito.GnodeToSegments.GNodeCommand.DualHeadGNodeCommand.TCommand(node, product);
                    }
                    break;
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
