using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Agito.GnodeToCNCSegments.Interfaces;
using Essentium3D.Agito.Segments;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand
{
    public class SCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<IToolHeadConvertable> _ToolHeads;
        public SCommand(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            _Node = node;
            _ToolHeads = toolHeads;
        }

        public List<CNCSegment> Parse()
        {
            return null;
        }
    }
}
