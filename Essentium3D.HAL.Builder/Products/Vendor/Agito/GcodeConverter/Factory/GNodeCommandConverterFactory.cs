using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using System.Collections.Generic;
using Essentium3D.HAL.Builder.Interfaces;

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

        public IGnodeConverter Create(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            switch (node.Command)
            {
                case 'G':
                    return new GCommand(node, toolHeads, conversionState);
                case 'M':
                    return new MCommand(node, toolHeads, conversionState);
                case 'S':
                    return new SCommand(node, toolHeads, conversionState);
                case 'T':
                    return new TCommand(node, toolHeads, conversionState);
            }
            return null;
        }
    }
}
