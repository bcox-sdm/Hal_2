using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand.DualHeadGNodeCommand
{
    public class MCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private IProduct _Product;
        public MCommand(Gnode.Gnode node, IProduct product)
        {
            _Node = node;
            _Product = product;
        }

        public List<CNCSegment> Parse()
        {
            switch (_Node.Code)
            {
                case 104:
                    return Parse_M104(_Node, _Product);
                case 109:
                    return Parse_M109(_Node, _Product);
            }
            return null;
        }

        private List<CNCSegment> Parse_M104(Gnode.Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            Register registerExtruderTemp = product.ToolHeads[node.Machine.ActiveTool].Heater.TemperatureReference;
              
            T9WriteToArray setRatio = new T9WriteToArray(registerExtruderTemp.ArrayType, registerExtruderTemp.Index, (int)node.Machine.ExtruderTemp* 1000);
            result.Add(setRatio.GetSegment());

            return result;
        }

        private List<CNCSegment> Parse_M109(Gnode.Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            Register registerExtruderTemp = product.ToolHeads[node.Machine.ActiveTool].Heater.TemperatureReference;

            T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait(registerExtruderTemp.ArrayType, registerExtruderTemp.Index, new int[] { 0, (int)node.Machine.ExtruderTemp * 1000, 0, 1 }, 203, TriggerType.EqualTo, 0);
            result.Add(wait.GetSegment());

            return result;
        }

    }
}
