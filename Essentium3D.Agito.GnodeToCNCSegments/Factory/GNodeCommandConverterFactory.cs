using Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Products.Vendor.Agito;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Factory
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

        public IGnodeConverter Create(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            switch (node.Command)
            {
                case 'G':
                    return new GCommand(node, toolHeads);
                case 'M':
                    return new MCommand(node, toolHeads);
                case 'S':
                    return new SCommand(node, toolHeads);
                case 'T':
                    return new TCommand(node, toolHeads);
            }
            return null;
        }
    }
}
