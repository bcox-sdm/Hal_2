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
                    return Parse_T0(_Node, _ToolHeads);
                case 1:
                    return Parse_T1(_Node, _ToolHeads);
            }
            return null;
        }

        private List<CNCSegment> Parse_T0(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {

            int activeHead = (int)node.Arguments['T'].Value;
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(ArrayType.GenData, 346, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());
            return result;
        }
        private List<CNCSegment> Parse_T1(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {

            int activeHead = (int)node.Arguments['T'].Value;
            List<CNCSegment> result = new List<CNCSegment>();
            T9WriteToArray activeHeadtoCNC = new T9WriteToArray(ArrayType.GenData, 346, activeHead); // Set flag for Error map swap active.
            result.Add(activeHeadtoCNC.GetSegment());
            return result;
        }
    }
}
