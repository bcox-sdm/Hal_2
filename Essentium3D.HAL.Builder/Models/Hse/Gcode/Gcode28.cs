using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;

using System;
using System.Collections.Generic;

namespace Essentium3D.HAL.Builder.Models
{
    /// <summary>
    /// Auto Home
    /// </summary>
    class Gcode28 : Gcode
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            var cs = conversionState as ConversionStateBase;

            // Local list to buffer motions
            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axisMotions = new List<AxisMove>();
            GCodeUtilities gCodeUtilites = new GCodeUtilities();

            // Get involved Tool Heads depending of Print Mode
            List<AgitoToolheadBase> involvedToolHeads = gCodeUtilites.GetInvolvedToolHeads(node, toolHeads, cs);

            // Buffer Motions
            foreach (AgitoToolheadBase toolHead in involvedToolHeads)
            {
                double[] offsets = toolHead.Offsets;
                AgitoMainAxis xAxis = toolHead._x;
                AgitoMainAxis yAxis = toolHead._y;
                Axis zAxis = (Axis)toolHead.Z;
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;

                axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(xAxis.HomePosition) });
                axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(yAxis.HomePosition) });

                gCodeUtilites.SetERatio(result, eAxis.CncRatio, 0, (int)toolHead.ID, cs);
            }


            int pathVectorUnitsToCounts(double x) => ((Axis)toolHeads[0].X).ConvertToCounts(x);

            //Set Path Vector Parameters
            result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                            pathVectorUnitsToCounts(conversionState.CNCParameters.PathAcceleration),
                                                            pathVectorUnitsToCounts(conversionState.CNCParameters.PathDeceleration),
                                                            (JerkType)conversionState.CNCParameters.PathJerk));

            // Combine buffered motions into single Linear Motion Command

            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / involvedToolHeads.Count);
            int feedRate = pathVectorUnitsToCounts(conversionState.CNCParameters.HomingXYSpeed * feedrateMultiplier);
            T1LinearMove newSegment = new T1LinearMove(axisMotions, feedRate, 0);
            result.Add(newSegment.GetSegment());

            // Update Conversion State
            conversionState.IsLastZMotion = false;
            return result;
        }
    }
}
