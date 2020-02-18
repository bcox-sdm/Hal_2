using Essentium.Converter;
using Essentium3d.Agito.Segments;
using Essentium3d.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Core;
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
        private Gnode _Node;
        private IProduct _Product;
        public MCommand(Gnode node, IProduct product)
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

        private List<CNCSegment> Parse_M104(Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();
  
            Register registerExtruderTemp = product.GetRegister("TempRefCNC_H1", node.Motion.ActiveTool);
          
            T9WriteToArray setRatio = new T9WriteToArray((ArrayType)Enum.Parse(typeof(ArrayType), registerExtruderTemp.ArrayType), registerExtruderTemp.Index, (int)node.Motion.ExtruderTemp* 1000);
            result.Add(setRatio.GetSegment());

            return result;
        }

        private List<CNCSegment> Parse_M109(Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            Register registerExtruderTemp = product.GetRegister("TempRefCNC_H1", node.Motion.ActiveTool);

            T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait((ArrayType)Enum.Parse(typeof(ArrayType), registerExtruderTemp.ArrayType), registerExtruderTemp.Index, new int[] { (int)node.Motion.ExtruderTemp, (int)node.ERatio* 1000, 1, 0 }, 103, TriggerType.EqualTo, 0);
            result.Add(wait.GetSegment());

            return result;
        }

    }
}
