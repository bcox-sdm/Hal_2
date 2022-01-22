using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.BaseGcodeClasses
{
    class GCodeUtilities
    {
        /// <summary>
        /// Returns an int from a string, such as 3 from "DUserParam[3]"
        /// </summary>
        /// <param name="register"></param>
        /// <returns></returns>
        public int GetRegisterIntFromString(string register)
        {
            return int.Parse(Regex.Match(register, @"\d+").Value);
        }
        /// <summary>
        /// Returns involved toolheads depending of the current Print Mode 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        public List<AgitoToolhead280> GetInvolvedToolHeads(Gnode.Gnode node, List<AgitoToolhead280> toolHeads, ConversionState conversionState)
        {
            List<AgitoToolhead280> involvedToolHeads = new List<AgitoToolhead280>();
            switch (conversionState.PrintMode)
            {
                case PrintMode.SEQUENTIAL_MODE:
                case PrintMode.INDEPENDENT_MODE:
                    involvedToolHeads.Add(toolHeads[node.Machine.ActiveTool]);
                    break;
                case PrintMode.COPY_MODE:
                    toolHeads.ForEach(th => involvedToolHeads.Add(th));
                    break;
                case PrintMode.MIRROR_MODE:
                    toolHeads.ForEach(th => involvedToolHeads.Add(th));
                    break;
                default:
                    break;
            }

            return involvedToolHeads;
        }
        /// <summary>
        /// Handles E ratio on Segments and internal ConversionState
        /// </summary>
        /// <param name="result"></param>
        /// <param name="registerExtRatio"></param>
        /// <param name="eRatio"></param>
        /// <param name="toolHeadId"></param>
        public void SetERatio(List<CNCSegment> result, Register registerExtRatio, int eRatio, int toolHeadId, ConversionState conversionState)
        {
            if (conversionState.LastEratio[toolHeadId] != eRatio) //Check if E ratio is different from 0
            {
                result.Add(CNCSegmentTypes.Get_T9_WriteToUserArray(
                       registerExtRatio.ArrayType,
                       registerExtRatio.Index,
                       eRatio,
                       registerExtRatio.PortId));

            }
            conversionState.LastEratio[toolHeadId] = eRatio;
        }
        public List<CNCSegment> GenerateParkSegments(ParkOptions park, IToolHeadHSE toolHead, int? feedrateOverride = null)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            Axis xAxis = (Axis)toolHead.X;
            Axis yAxis = (Axis)toolHead.Y;
            int feedrate = xAxis.ConvertToCounts(feedrateOverride ?? toolHead.ParkParameters[park][(int)ParkArgs.XYSpeed]);

            List<AxisMove> axisMotions = new List<AxisMove>();
            axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[park][(int)ParkArgs.X]) });
            axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[park][(int)ParkArgs.Y]) });
            T1LinearMove newSegment = new T1LinearMove(axisMotions, feedrate, 0);

            result.Add(newSegment.GetSegment());

            return result;
        }

        public class WipeParameters
        {
            public double[] wipePosition;
            public double wipeFeedrate;
            public List<double[]> wipeMoves;
        }

        public static WipeParameters GetWipeParameters(int wipeID, AgitoToolhead280 toolHead)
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

        public List<CNCSegment> GenerateWipeSegments(int wipeID, List<AgitoToolhead280> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolhead280> tools = (from toolhead in toolHeads select toolhead).ToList();

            WipeParameters wp_test = GetWipeParameters(wipeID, tools[0]);
            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / tools.Count);
            int wipeFeedrateCounts = tools[0]._x.ConvertToCounts(wp_test.wipeFeedrate * feedrateMultiplier);

            for (int i = 0; i < tools[0].WipeMoves[(WipeOptions)wipeID].Count; ++i)
            {
                List<AxisMove> axisMotions = new List<AxisMove>();

                foreach (AgitoToolhead280 toolHead in tools)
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
