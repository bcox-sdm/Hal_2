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
            //TODO: Check which is the active tool
            //TODO: If different load tool change routine
            //TOOD: Change ToolHead on MachineState
            return null;
        }
    }
}
