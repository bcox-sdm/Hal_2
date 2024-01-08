using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;
using Essentium3D.Hse.Interfaces.ToolHeads;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// 
    /// </summary>
    public static class ParkUtilities
    {
        public static List<CNCSegment> GenerateParkSegments(ParkOptions park, IToolhead toolHead, int? feedrateOverride = null)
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
