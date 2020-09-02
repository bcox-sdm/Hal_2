using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.GnodeToCNCSegments.Interfaces;
using Essentium3D.Agito.Domain.Interfaces;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand
{
    public class MCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private List<IToolHeadConvertable> ToolHeads;
        public MCommand(Gnode.Gnode node, List<IToolHeadConvertable> product)
        {
            _Node = node;
            ToolHeads = product;
        }

        public List<CNCSegment> Parse()
        {
            switch (_Node.Code)
            {
                case 104:
                    return Parse_M104(_Node, ToolHeads);
                case 109:
                    return Parse_M109(_Node, ToolHeads);
                case 900:
                    return Parse_M900(_Node, ToolHeads);
            }
            return null;
        }

        private List<CNCSegment> Parse_M104(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = toolHeads[node.Machine.ActiveTool];
            var heaterAxis = toolHead.getHeater(); 
            Register registerTempRef = heaterAxis.TemperatureReference;
          
            T9WriteToArray setRatio = new T9WriteToArray( registerTempRef.ArrayType, registerTempRef.Index, (int)(node.Machine.ExtruderTemp * AuxiliaryConstants.C_TO_milliC_MULTIPLIER), registerTempRef.PortId);
            result.Add(setRatio.GetSegment());

            return result;
        }

        private List<CNCSegment> Parse_M109(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = toolHeads[node.Machine.ActiveTool];
            var heaterAxis = toolHead.getHeater();
            Register registerTempRef = heaterAxis.TemperatureReference;
            Register registerTemp = heaterAxis.Temperature;
            Register registerAboveTemp = heaterAxis.AboveTemperature;

            T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait(
                registerTempRef.ArrayType,
                registerTempRef.Index-1,   
                new int[] {0 , (int)node.Machine.ExtruderTemp*AuxiliaryConstants.C_TO_milliC_MULTIPLIER, 0, AuxiliaryConstants.RESET_TEMP_FLAG}, // 0: is due reserved for cncCommands, last 1 is to reset above temperature
                registerAboveTemp.Index,
                TriggerType.EqualTo,
                AuxiliaryConstants.ABOVE_TEMP_FLAG,
                registerTempRef.PortId);
            result.Add(wait.GetSegment());

            return result;
        }

        private List<CNCSegment> Parse_M900(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = toolHeads[node.Machine.ActiveTool];
            var extruder = toolHead.getExtruder();
            Register kValue = extruder.CncKValue;

            T9WriteToArray setRatio = new T9WriteToArray(kValue.ArrayType, kValue.Index, (int)(node.Machine.KValue * AuxiliaryConstants.K_VALUE_MULTIPLIER), kValue.PortId);
            result.Add(setRatio.GetSegment());

            return result;
        }

    }
}
