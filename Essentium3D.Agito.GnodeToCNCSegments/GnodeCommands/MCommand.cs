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
                case 106:
                    return Parse_M106(_Node, ToolHeads);
                case 107:
                    return Parse_M107(_Node, ToolHeads);
                case 109:
                    return Parse_M109(_Node, ToolHeads);
                case 900:
                    return Parse_M900(_Node, ToolHeads);
            }
            return null;
        }

        private List<CNCSegment> Parse_M107(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = toolHeads[node.Machine.ActiveTool];
            var partFan = toolHead.getPartFan();
            Register regEnable = partFan.getRegEnable();

            T9WriteToArray enableFan = new T9WriteToArray(regEnable.ArrayType, regEnable.Index, (int)ON_OFF.OFF, regEnable.PortId);
            result.Add(enableFan.GetSegment());
            return result;
        }

        private List<CNCSegment> Parse_M106(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = toolHeads[node.Machine.ActiveTool];
            var partFan = toolHead.getPartFan();
            Register regEnable = partFan.getRegEnable();
            Register refDutyCycle = partFan.getRegDutyCycle();

            T9WriteToArray enableFan = new T9WriteToArray(regEnable.ArrayType, regEnable.Index, (int)ON_OFF.ON, regEnable.PortId);
            result.Add(enableFan.GetSegment());

            int normDuty = (int)(node.Machine.FanSpeed*100/255);
            T9WriteToArray setDuty = new T9WriteToArray(refDutyCycle.ArrayType, refDutyCycle.Index, normDuty, refDutyCycle.PortId);
            result.Add(setDuty.GetSegment());
            return result;
        }

        private List<CNCSegment> Parse_M104(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = toolHeads[node.Machine.ActiveTool];
            var heaterAxis = toolHead.getHeater(); 
            Register registerTempRef = heaterAxis.Reg_TemperatureReference;
            double[] offsets = toolHead.Offsets;

            T9WriteToArray setRatio = new T9WriteToArray( registerTempRef.ArrayType, registerTempRef.Index, 
                (int)((node.Machine.ExtruderTemp) * AuxiliaryConstants.C_TO_milliC_MULTIPLIER), registerTempRef.PortId);
            result.Add(setRatio.GetSegment());

            return result;
        }

        private List<CNCSegment> Parse_M109(Gnode.Gnode node, List<IToolHeadConvertable> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();
            var toolHead = toolHeads[node.Machine.ActiveTool];
            var heaterAxis = toolHead.getHeater();
            Register registerTempRef = heaterAxis.Reg_TemperatureReference;
            Register registerTemp = heaterAxis.Reg_Temperature;
            Register registerAboveTemp = heaterAxis.Reg_AboveTemperature;
            double[] offsets = toolHead.Offsets;

            T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait(
                registerTempRef.ArrayType,
                registerTempRef.Index-1,   
                new int[] {0 , (int)(node.Machine.ExtruderTemp) *AuxiliaryConstants.C_TO_milliC_MULTIPLIER, 0, AuxiliaryConstants.RESET_TEMP_FLAG}, // 0: is due reserved for cncCommands, last 1 is to reset above temperature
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
