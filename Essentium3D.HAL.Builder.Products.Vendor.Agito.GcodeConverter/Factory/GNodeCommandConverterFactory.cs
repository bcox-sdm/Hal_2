using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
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
    public sealed class GnodeCommandsConverterFactory
    {

        #region Singleton
        private static GnodeCommandsConverterFactory instance = new GnodeCommandsConverterFactory();
        static GnodeCommandsConverterFactory()
        {
        }
        private GnodeCommandsConverterFactory()
        {
        }

        public static GnodeCommandsConverterFactory Instance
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
