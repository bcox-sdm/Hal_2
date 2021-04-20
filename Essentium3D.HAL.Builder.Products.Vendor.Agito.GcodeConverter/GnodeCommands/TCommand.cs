using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Interfaces;
using Essentium3D.Agito.Core.Segments;
using System.Collections.Generic;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.GnodeCommands
{
    public class TCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<IToolHeadConvertable> _ToolHeads;
        public TCommand(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            _Node = node;
            _ToolHeads = toolHeads;
        }

        public List<CNCSegment> Parse()
        {
            //TODO: Write Active toolHead to Register
            switch (_Node.Code)
            {
                case 0:
                case 1:
                    return null;
            }
            return null;
        }

    }
}
