using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses.Gcodes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.HSE_240.GcodeClasses.Gcodes
{
    /// <summary>
    /// Cleaning Routine: 
    /// G12: Both heads perform cleaning routine
    /// G12 T[0-9]: Selected T[0-9] performs cleaning routine
    /// </summary>
    class Gcode12 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            throw new NotImplementedException();
        }

        //TODO: Consider moving to utility class
        public class WipeParameters
        {
            public double[] wipePosition;
            public double wipeFeedrate;
            public List<double[]> wipeMoves;
        }

        //TODO: Consider movint to utility class
        public WipeParameters GetWipeParameters(int wipeID, AgitoToolhead toolHead)
        {
            WipeParameters wp = new WipeParameters();

            switch (wipeID)
            {
                case 0:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Blade];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Blade];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Blade];
                    break;
                case 1:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Brush];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Brush];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Brush];
                    break;
                case 2:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Both];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Both];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Both];
                    break;
                default:
                    wp.wipePosition = toolHead.WipePosition[WipeOptions.Blade];
                    wp.wipeFeedrate = toolHead.WipeFeedrate[WipeOptions.Blade];
                    wp.wipeMoves = toolHead.WipeMoves[WipeOptions.Blade];
                    break;
            }

            return wp;
        }

        //TODO: Consider movint to utility class
        public List<CNCSegment> GenerateWipeSegments(int wipeID, List<AgitoToolhead> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolhead> tools = (from toolhead in toolHeads select toolhead).ToList();

            WipeParameters wp_test = GetWipeParameters(wipeID, tools[0]);
            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / tools.Count);
            int wipeFeedrateCounts = tools[0]._x.ConvertToCounts(wp_test.wipeFeedrate * feedrateMultiplier);

            for (int i = 0; i < tools[0].WipeMoves[(WipeOptions)wipeID].Count; ++i)
            {
                List<AxisMove> axisMotions = new List<AxisMove>();

                foreach (AgitoToolhead toolHead in tools)
                {
                    WipeParameters wp = GetWipeParameters(wipeID, toolHead);

                    AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                    Register registerExtRatio = eAxis.CncRatio;
                    //SetERatio(result, registerExtRatio, 0, toolHead.getId());
                    Axis xAxis = (Axis)toolHead.X;
                    Axis yAxis = (Axis)toolHead.Y;

                    double[] wipePosition = wp.wipePosition;
                    double[] wipeMove = wp.wipeMoves[i];

                    axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wipePosition[0] + wipeMove[0]) });
                    axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wipePosition[1] + wipeMove[1]) });
                }

                T1LinearMove newSegment = new T1LinearMove(axisMotions, wipeFeedrateCounts, wipeFeedrateCounts);
                result.Add(newSegment.GetSegment());
            }

            if (result.Count > 0)
            {
                result.Last().EndVelocity = 0;
            }

            return result;
        }
    }
}
