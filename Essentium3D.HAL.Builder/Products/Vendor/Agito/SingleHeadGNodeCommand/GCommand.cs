using Essentium3D.Agito.Segments;
using Essentium3D.Agito.Segments.GnodeToSegments.Segment;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using System.Runtime.Remoting.Channels;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GnodeToSegments.GNodeCommand
{
    public class GCommand : IGnodeConverter
    {
        private Gnode.Gnode _Node;
        private IProduct _Product;
        public GCommand(Gnode.Gnode node, IProduct product)
        {
            _Node = node;
            _Product = product;
        }

        public List<CNCSegment> Parse()
        {
            switch (_Node.Code)
            {
                case 0:
                case 1:
                case 28:
                    return Parse_G0_1(_Node, _Product);
                case 92:
                    return Parse_G92(_Node, _Product);

            }
            return null;
        }

        private List<CNCSegment> Parse_G0_1(Gnode.Gnode node, IProduct product)
        {

            List<CNCSegment> result = new List<CNCSegment>();

            List<AxisMove> axis = new List<AxisMove>();
            List<AxisMove> axisZ = new List<AxisMove>();

            var toolHead = product.ToolHeads[node.Machine.ActiveTool];

            Axis xAxis = toolHead.X;
            Axis yAxis = toolHead.Y;
            Axis zAxis = toolHead.Z;
            Axis eAxis = toolHead.Extruder;
            Register registerExtRatio = toolHead.Extruder.CncRatio;
            Register registerExtTarget = toolHead.Extruder.CncTarget;
            Register registerMotionMode = toolHead.Extruder.CncMotionMode;
            Register registerExtSpeed = toolHead.Extruder.CncSpeed;

            //TODO: Change to Enum
            if (node.Arguments.ContainsKey('X'))
            {
                axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X) });
            }
            if (node.Arguments.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y) });
            }


            if (node.Arguments.ContainsKey('Z'))  //Assuming we only have Z only motions
            {
                int feedRate = zAxis.ConvertToCounts(node.Machine.Feedrate);
                if (node.Code == 28)
                {
                    feedRate = AuxiliaryConstants.G28_FEEDRATE_Z_TEMPORARY_MM_S;
                }
                axisZ.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z) });
                var newSegmentZ = new T1LinearMove(axisZ, feedRate, 0);
                //TODO: Need to replace HardCoded for dynamic segments
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(100, zAxis.ConvertToCounts(100), zAxis.ConvertToCounts(100), JerkType.us3904));
                result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       0,
                       eAxis.PortId));
                result.Add(newSegmentZ.GetSegment());
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(100, xAxis.ConvertToCounts(10000), xAxis.ConvertToCounts(10000), JerkType.us3904));
            }

            if (node.Arguments.ContainsKey('E'))
            {
                if (node.IsOnlyEMove)  //Only E motion || node.IsOnlyEMove
                {
                    //Conversion to Micrometers
                    int feedRate = eAxis.ConvertToCounts(node.Machine.Feedrate);
                    int targetPosition = eAxis.ConvertToCounts(node.E);  // [um] 
                    if (node.Code == 28)
                    {
                        feedRate = eAxis.ConvertToCounts(AuxiliaryConstants.G28_FEEDRATE_E_TEMPORARY_MM_S);  // [um/s] TODO: Use CNCInit default Home Speed
                    }
                    var wait = new T18MultipleWriteToUserArrayAndWait(
                                registerExtTarget.ArrayType,
                                registerExtTarget.Index,
                                new int[] { targetPosition, feedRate, 1, (int)ExtruderMotionModeType.PTP },
                                registerMotionMode.Index,
                                TriggerType.EqualTo,
                                (int)ExtruderMotionModeType.STANDBY,
                                cncAxisId: eAxis.PortId);
                    result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       0,
                       eAxis.PortId));
                    result.Add(wait.GetSegment());
                    
                }
                else
                {
                    //TODO: This should only be added the first E motion not all
                    var setRatio = new T9WriteToArray(
                        registerExtRatio.ArrayType,
                        registerExtRatio.Index,
                        (int)(node.ERatio * AuxiliaryConstants.E_RATIO_MULTIPLIER * xAxis.UserUnits.UnitsPerCountRatio * eAxis.UserUnits.CountsPerUnitRatio),
                        cncAxisId: eAxis.PortId);
                    result.Add(setRatio.GetSegment());
                }
            }
            else
            {
                result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       0,
                       eAxis.PortId));
            }
            if (axis.Count > 0)
            {
                int feedRate = xAxis.ConvertToCounts(node.Machine.Feedrate);
                if (node.Code == 28)
                {
                    feedRate = xAxis.ConvertToCounts(100); // [um/s] TODO: Use CNCInit default Home Speed
                }
                T1LinearMove newSegment = new T1LinearMove(axis, feedRate, 0);
                result.Add(newSegment.GetSegment());
            }

            return result;
        }


        private List<CNCSegment> Parse_G92(Gnode.Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AxisMove> axis = new List<AxisMove>();
            var toolHead = product.GetToolHeadById(node.Machine.ActiveTool);

            Axis xAxis = toolHead.X;
            Axis yAxis = toolHead.Y;
            Axis zAxis = toolHead.Z;
            Axis eAxis = toolHead.Extruder;
            Register registerExtRatio = toolHead.Extruder.CncRatio;
            Register registerExtTarget = toolHead.Extruder.CncTarget;
            Register registerMotionMode = toolHead.Extruder.CncMotionMode;
            Register registerExtSpeed = toolHead.Extruder.CncSpeed;

            if (node.Arguments.ContainsKey('X'))
            {
                axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(node.X) });
            }
            if (node.Arguments.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(node.Y) });
            }
            if (node.Arguments.ContainsKey('Z'))
            {
                axis.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = zAxis.ConvertToCounts(node.Z) });
            }
            if (node.Arguments.ContainsKey('E'))
            {
                int targetPosition = eAxis.ConvertToCounts(node.E);  
                var wait = new T18MultipleWriteToUserArrayAndWait(
                    registerExtTarget.ArrayType, registerExtTarget.Index,
                    new int[] { targetPosition, 0, 1, (int)ExtruderMotionModeType.SET_POSITION }, // 0 is for extruderSpeed, 1 is for extruderSynchronizationEnabled
                    registerMotionMode.Index,
                    TriggerType.EqualTo,
                    (int)ExtruderMotionModeType.STANDBY,
                    cncAxisId: eAxis.PortId);
                result.Add(wait.GetSegment());
            }
            if (axis.Count > 0)
            {
                T13SetPositions newSegment = new T13SetPositions(axis);
                result.Add(newSegment.GetSegment());
            }
            return result;
        }
    }
}
