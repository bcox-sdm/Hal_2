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
using Essentium3D.HAL.Builder.Products.HSE_Components;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand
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
            var toolHead = product.ToolHeads[node.Machine.ActiveTool];
            var heaterAxis = toolHead.Heater; 
            Register registerTempRef = toolHead.Heater.TemperatureReference;
          
            T9WriteToArray setRatio = new T9WriteToArray( registerTempRef.ArrayType, registerTempRef.Index, (int)(node.Machine.ExtruderTemp * AuxiliaryConstants.C_TO_milliC_MULTIPLIER), cncAxisId: heaterAxis.PortId);
            result.Add(setRatio.GetSegment());

            return result;
        }

        private List<CNCSegment> Parse_M109(Gnode.Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = product.GetToolHeadById(node.Machine.ActiveTool);
            var heaterAxis = toolHead.Heater;
            Register registerTempRef = toolHead.Heater.TemperatureReference;
            Register registerTemp = toolHead.Heater.Temperature;
            Register registerAboveTemp = toolHead.Heater.AboveTemperature;

            T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait(
                registerTempRef.ArrayType,
                registerTempRef.Index-1,   
                new int[] {0 , (int)node.Machine.ExtruderTemp*AuxiliaryConstants.C_TO_milliC_MULTIPLIER, 0, AuxiliaryConstants.RESET_TEMP_FLAG}, // 0: is due reserved for cncCommands, last 1 is to reset above temperature
                registerAboveTemp.Index,
                TriggerType.EqualTo,
                AuxiliaryConstants.ABOVE_TEMP_FLAG,
                cncAxisId: heaterAxis.PortId);
            result.Add(wait.GetSegment());

            return result;
        }

    }
}
