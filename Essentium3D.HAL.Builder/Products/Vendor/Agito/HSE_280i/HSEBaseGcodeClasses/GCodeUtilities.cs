using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.GcodeConverter
{
    class GCodeUtilities
    {
        /// <summary>
        /// Returns involved toolheads depending of the current Print Mode 
        /// </summary>
        /// <param name="node"></param>
        /// <param name="toolHeads"></param>
        /// <returns></returns>
        public List<AgitoToolhead> GetInvolvedToolHeads(Gnode.Gnode node, List<AgitoToolhead> toolHeads, ConversionState conversionState)
        {
            List<AgitoToolhead> involvedToolHeads = new List<AgitoToolhead>();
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
    }
}
