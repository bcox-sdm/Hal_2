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

        public IGnodeConverter Create(Gnode.Gnode node, List<AgitoToolhead> toolHeads)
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
