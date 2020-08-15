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
using Essentium3D.HAL.Builder.Configuration.Vendor.Agito.HSE.Common.Registers;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;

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
                axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = (int)(node.X * xAxis.UserUnits.Denominator / xAxis.UserUnits.Numerator) });
            }
            if (node.Arguments.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = (int)(node.Y * yAxis.UserUnits.Denominator / yAxis.UserUnits.Numerator) });
            }


            if (node.Arguments.ContainsKey('Z'))
            {
                int feedRate = (int)(node.Machine.Feedrate * zAxis.UserUnits.Denominator / zAxis.UserUnits.Numerator);
                if (node.Code == 28)
                {
                    feedRate = 100000;
                }
                axisZ.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = (int)(node.Z * zAxis.UserUnits.Denominator / zAxis.UserUnits.Numerator) });
                var newSegmentZ = new T1LinearMove(axisZ, feedRate, 0);
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(100, zAxis.ConvertToCounts(100), zAxis.ConvertToCounts(100),JerkType.us3904));
                result.Add(newSegmentZ.GetSegment());
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(100, xAxis.ConvertToCounts(10000), xAxis.ConvertToCounts(10000), JerkType.us3904));
            }

            if (node.Arguments.ContainsKey('E'))
            {
                if (axis.Count == 0 && axisZ.Count == 0)  //Only E motion || node.IsOnlyEMove
                {
                    //Conversion to Micrometers
                    int feedRate = (int)(node.Machine.Feedrate  * 1000 );  // [um/s] 
                    int targetPosition = (int)(node.E * 1000);  // [um] 
                    if (node.Code == 28)
                    {
                        feedRate = 100000;  // [um/s] TODO: Use CNCInit default Home Speed
                    }
                    var wait = new T18MultipleWriteToUserArrayAndWait( 
                        registerExtTarget.ArrayType,
                        registerExtTarget.Index,
                        new int[] { targetPosition,feedRate, 1, (int)ExtruderMotionModeType.PTP },
                        registerMotionMode.Index,
                        TriggerType.EqualTo,
                        (int)ExtruderMotionModeType.STANDBY);
                    result.Add(wait.GetSegment());
                }
                else
                {
                    var setRatio = new T9WriteToArray(
                        registerExtRatio.ArrayType,
                        registerExtRatio.Index,
                        (int)(node.E * eAxis.UserUnits.Denominator / eAxis.UserUnits.Numerator));
                    result.Add(setRatio.GetSegment());
                }
            }
            if (axis.Count > 0)
            {
                int feedRate = (int)(node.Machine.Feedrate * xAxis.UserUnits.Denominator / xAxis.UserUnits.Numerator);
                if (node.Code == 28)
                {
                    feedRate = 100000; // [um/s] TODO: Use CNCInit default Home Speed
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
                axis.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = (int)(node.X * xAxis.UserUnits.Denominator / xAxis.UserUnits.Numerator) });
            }
            if (node.Arguments.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = (int)(node.Y * yAxis.UserUnits.Denominator / yAxis.UserUnits.Numerator) });
            }
            if (node.Arguments.ContainsKey('Z'))
            {
                axis.Add(new AxisMove() { Port = zAxis.PortId, TargetPosition = (int)(node.Z * zAxis.UserUnits.Denominator / zAxis.UserUnits.Numerator) });
            }
            if (node.Arguments.ContainsKey('E'))
            {
                //Conversion to Micrometers
                int targetPosition = (int)(node.E * eAxis.UserUnits.Denominator / eAxis.UserUnits.Numerator);  // [denominator] 
                var wait = new T18MultipleWriteToUserArrayAndWait(
                    registerExtTarget.ArrayType, registerExtTarget.Index,
                    new int[] { targetPosition, 0, 1, (int)ExtruderMotionModeType.SET_POSITION },
                    registerMotionMode.Index,
                    TriggerType.EqualTo,
                    (int)ExtruderMotionModeType.STANDBY);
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
