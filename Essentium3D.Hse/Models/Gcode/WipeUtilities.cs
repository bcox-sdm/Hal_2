using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Hse.Enumerations;
using System;
using System.Collections.Generic;
using System.Linq;
using CommonNet6;
using Essentium3D.Hse.Models.Agito;
using CommonNet6.Models.Peripherals;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// 
    /// </summary>
    public static class WipeUtilities
    {
        public static List<CNCSegment> GenerateWipeSegments(WipeOptions wipeOption, List<AgitoToolheadBase> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            //List<AgitoToolheadBase> tools = (from toolhead in toolHeads select toolhead).ToList();

            // Scale feedrate to match multiple toolheads motion
            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / toolHeads.Count);

            // Iterate over each of the motions
            for (int i = 0; i < toolHeads[0].WipeMoves[wipeOption].Count; ++i)
            {
                List<AxisMove> axisMotions = new List<AxisMove>();

                WipeParameters wp = new WipeParameters();

                // Iterate through all toolheads for parallel motion
                foreach (AgitoToolheadBase toolHead in toolHeads)
                {
                    wp = new WipeParameters()
                    {
                        wipePosition = toolHead.WipePosition[wipeOption],
                        wipeFeedrate = toolHead.WipeFeedrate[wipeOption],
                        wipeMoves = toolHead.WipeMoves[wipeOption]
                    };


                    Axis xAxis = (Axis)toolHead.X;
                    Axis yAxis = (Axis)toolHead.Y;

                    // Get Wipe origin
                    double[] wipePosition = wp.wipePosition;

                    // Get Wipe Moves around origin
                    double[] wipeMove = wp.wipeMoves[i];

                    axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(wipePosition[0] + wipeMove[0]) });
                    axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(wipePosition[1] + wipeMove[1]) });
                }

                int wipeFeedrateCounts = ConversionUtilities.PathUnitsToCounts(wp.wipeFeedrate * feedrateMultiplier);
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
