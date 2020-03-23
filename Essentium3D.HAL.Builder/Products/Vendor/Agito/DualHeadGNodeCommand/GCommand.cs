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
    public class GCommand : IGnodeConverter
    {
        private Gnode _Node;
        private IProduct _Product;
        public GCommand(Gnode node, IProduct product) {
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

        private List<CNCSegment> Parse_G0_1(Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AxisMove> axis = new List<AxisMove>();
            List<AxisMove> axisZ = new List<AxisMove>();
            Axis xaxis = product.GetToolHeadAxis("X", node.Motion.ActiveTool);
            Axis yaxis = product.GetToolHeadAxis("Y", node.Motion.ActiveTool);
            Axis zaxis = product.GetToolHeadAxis("Z1",node.Motion.ActiveTool);
            Axis eaxis = product.GetToolHeadAxis("E", node.Motion.ActiveTool);
            Register registerExtRation = product.GetRegister("Ext_c_ratio", node.Motion.ActiveTool);
            Register registerExtTrgt = product.GetRegister("ExtTrgt", node.Motion.ActiveTool);
            if (node.ArgsDictionary.ContainsKey('X'))
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), xaxis.Port), TargetPosition = (int)(node.X * xaxis.UserUnits.Denominator / xaxis.UserUnits.Numerator) });
            }
            if (node.ArgsDictionary.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), yaxis.Port), TargetPosition = (int)(node.Y * yaxis.UserUnits.Denominator / yaxis.UserUnits.Numerator) });
            }


            if (node.ArgsDictionary.ContainsKey('Z'))
            {
                int feedRate = (int)(node.Motion.Feedrate * zaxis.UserUnits.Denominator / zaxis.UserUnits.Numerator);
                if (node.Code == 28)
                {
                    feedRate = 100000;
                }
                axisZ.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), zaxis.Port), TargetPosition = (int)(node.Z * zaxis.UserUnits.Denominator / zaxis.UserUnits.Numerator) });
                T1LinearMove newSegmentZ = new T1LinearMove(axisZ, feedRate, 0);
                result.Add(newSegmentZ.GetSegment());
            }

            if (node.ArgsDictionary.ContainsKey('E'))
            {
                if (axis.Count == 0 && axisZ.Count == 0)
                {
                    int feedRate = (int)(node.Motion.Feedrate * 1000);
                    if (node.Code == 28)
                    {
                        feedRate = 100000;
                    }
                    T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait((ArrayType)Enum.Parse(typeof(ArrayType), registerExtTrgt.ArrayType), registerExtTrgt.Index, new int[] { (int)(node.E * eaxis.UserUnits.Denominator / eaxis.UserUnits.Numerator), feedRate, 1, (int)ExtruderMotionModeType.PTP }, 103, TriggerType.EqualTo, (int)ExtruderMotionModeType.STANDBY);
                    result.Add(wait.GetSegment());
                }
                else
                {
                    T9WriteToArray setRatio = new T9WriteToArray((ArrayType)Enum.Parse(typeof(ArrayType), registerExtRation.ArrayType), registerExtRation.Index, (int)(node.E * eaxis.UserUnits.Denominator / eaxis.UserUnits.Numerator));
                    result.Add(setRatio.GetSegment());
                }
            }
            if (axis.Count > 0)
            {
                int feedRate = (int)(node.Motion.Feedrate  * xaxis.UserUnits.Denominator / xaxis.UserUnits.Numerator);
                if (node.Code == 28)
                {
                    feedRate = 100000;
                }
                T1LinearMove newSegment = new T1LinearMove(axis, feedRate, 0);
                result.Add(newSegment.GetSegment());
            }

            return result;
        }


        private List<CNCSegment> Parse_G92(Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AxisMove> axis = new List<AxisMove>();
            Axis xaxis = product.GetToolHeadAxis("X", node.Motion.ActiveTool);
            Axis yaxis = product.GetToolHeadAxis("Y", node.Motion.ActiveTool);
            Axis zaxis = product.GetToolHeadAxis("Z", node.Motion.ActiveTool);
            Axis eaxis = product.GetToolHeadAxis("E", node.Motion.ActiveTool);
            Register registerExtRation = product.GetRegister("Ext_c_ratio", node.Motion.ActiveTool);
            Register registerExtTrgt = product.GetRegister("ExtTrgt", node.Motion.ActiveTool);

            if (node.ArgsDictionary.ContainsKey('X'))
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), xaxis.Port), TargetPosition = (int)(node.X * xaxis.UserUnits.Denominator / xaxis.UserUnits.Numerator) });
            }
            if (node.ArgsDictionary.ContainsKey('Y'))
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), yaxis.Port), TargetPosition = (int)(node.Y * yaxis.UserUnits.Denominator / yaxis.UserUnits.Numerator) });
            }
            if (node.ArgsDictionary.ContainsKey('Z'))
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), zaxis.Port), TargetPosition = (int)(node.Z * zaxis.UserUnits.Denominator / zaxis.UserUnits.Numerator) });
            }
            if (node.ArgsDictionary.ContainsKey('E'))
            {

                T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait((ArrayType)Enum.Parse(typeof(ArrayType), registerExtTrgt.ArrayType), registerExtTrgt.Index, new int[] { (int)(node.E * eaxis.UserUnits.Denominator / eaxis.UserUnits.Numerator), 0, 1, (int)ExtruderMotionModeType.SET_POSITION }, 103, TriggerType.EqualTo, (int)ExtruderMotionModeType.STANDBY);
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
