using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Auto Home
    /// </summary>
    class Gcode28 : GcodeBase
    {
        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionState conversionState)
        {
            var cs = conversionState as ConversionStateBase;

            // Local list to buffer motions
            List<CNCSegment> result = new List<CNCSegment>();
            List<AxisMove> axisMotions = new List<AxisMove>();
            

            // Get involved Tool Heads depending of Print Mode
            var involvedToolHeads = conversionState.GetInvolvedToolHeads(node);

            // Buffer Motions
            foreach (var toolHeadId in involvedToolHeads)
            {
                var toolHead = toolHeads[toolHeadId];
                double[] offsets = toolHead.Offsets;
                var xAxis = toolHead.X;
                var yAxis = toolHead.Y;
                Axis zAxis = (Axis)toolHead.Z;
                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;

                axisMotions.Add(new AxisMove() { Port = (xAxis as AgitoMainAxis).PortId, TargetPosition = xAxis.ConvertToCounts(xAxis.HomePosition) });
                axisMotions.Add(new AxisMove() { Port = (yAxis as AgitoMainAxis).PortId, TargetPosition = yAxis.ConvertToCounts(yAxis.HomePosition) });

                conversionState.SetERatio(result, eAxis.CncRatio, 0, (int)toolHead.ID);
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
