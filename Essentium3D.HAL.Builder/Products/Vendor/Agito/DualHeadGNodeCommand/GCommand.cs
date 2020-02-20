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
            Axis xaxis = product.GetAxis("X", node.Motion.ActiveTool);
            Axis yaxis = product.GetAxis("Y", node.Motion.ActiveTool);
            Axis zaxis = product.GetAxis("Z1",node.Motion.ActiveTool);
            Axis eaxis = product.GetAxis("E", node.Motion.ActiveTool);
            Register registerExtRation = product.GetRegister("Ext_c_ratio", node.Motion.ActiveTool);
            Register registerExtTrgt = product.GetRegister("ExtTrgt", node.Motion.ActiveTool);
            
            if (node.X_delta != 0)
            {
               axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse( typeof(CNCAxisId), xaxis.Port) , TargetPosition = (int)(node.X_delta * xaxis.Denominator* xaxis.Numerator) });
            }
            if (node.Y_delta != 0)
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), yaxis.Port), TargetPosition = (int)(node.Y_delta * xaxis.Denominator * xaxis.Numerator) });
            }
            if (node.Z_delta != 0)
            {
                axisZ.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), zaxis.Port), TargetPosition = (int)(node.Z_delta * xaxis.Denominator * xaxis.Numerator) });
                T1LinearMove newSegmentZ = new T1LinearMove(axisZ, (int)node.ERatio, node.Motion.ActiveTool);
                result.Add(newSegmentZ.GetSegment());
            }
            if (node.ERatio != 0)
            {
                if (axis.Count == 0 && axisZ.Count==0) {
                    
                    T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait((ArrayType)Enum.Parse(typeof(ArrayType), registerExtTrgt.ArrayType), registerExtTrgt.Index, new int[] {(int)(node.E_delta* eaxis.Numerator* eaxis.Denominator) , (int)node.ERatio,1, (int)ExtruderMotionModeType.PTP },103,TriggerType.EqualTo,0);
                    result.Add(wait.GetSegment());
                }
                else
                {
                    T9WriteToArray setRatio = new T9WriteToArray((ArrayType)Enum.Parse(typeof(ArrayType), registerExtRation.ArrayType), registerExtRation.Index, (int)node.ERatio);
                    result.Add(setRatio.GetSegment());
                }
            }
            if (axis.Count > 0)
            {
                T1LinearMove newSegment = new T1LinearMove(axis, (int)node.ERatio, 0);
                result.Add(newSegment.GetSegment());
            }

            return result;
        }


        private List<CNCSegment> Parse_G92(Gnode node, IProduct product)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AxisMove> axis = new List<AxisMove>();
            Axis xaxis = product.GetAxis("X", node.Motion.ActiveTool);
            Axis yaxis = product.GetAxis("Y", node.Motion.ActiveTool);
            Axis zaxis = product.GetAxis("Z", node.Motion.ActiveTool);
            Axis eaxis = product.GetAxis("E", node.Motion.ActiveTool);
            Register registerExtRation = product.GetRegister("Ext_c_ratio", node.Motion.ActiveTool);
            Register registerExtTrgt = product.GetRegister("ExtTrgt", node.Motion.ActiveTool);

            if (node.X_delta != 0)
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), xaxis.Port), TargetPosition = (int)node.X_delta });
            }
            if (node.Y_delta != 0)
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), yaxis.Port), TargetPosition = (int)node.Y_delta });
            }
            if (node.Z_delta != 0)
            {
                axis.Add(new AxisMove() { Axis = (CNCAxisId)Enum.Parse(typeof(CNCAxisId), zaxis.Port), TargetPosition = (int)node.Z_delta });
            }
            if (node.ERatio != 0)
            {
                //TODO : Define values Array
                T18MultipleWriteToUserArrayAndWait wait = new T18MultipleWriteToUserArrayAndWait((ArrayType)Enum.Parse(typeof(ArrayType), registerExtTrgt.ArrayType), registerExtTrgt.Index, new int[] { (int)node.E_delta, (int)node.ERatio, 1, 0 }, 103, TriggerType.EqualTo, 0);
                result.Add(wait.GetSegment());

            }
            T13SetPositions newSegment = new T13SetPositions(axis);
            result.Add(newSegment.GetSegment());

            return result;
        }
    }
}
