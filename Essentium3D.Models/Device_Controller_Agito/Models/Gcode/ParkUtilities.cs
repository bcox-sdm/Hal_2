using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Hse.Enumerations;
using System.Collections.Generic;
using Essentium3D.Hse.Interfaces.ToolHeads;
using CommonNet6;
using System.Management;
using Essentium3D.Hse.Models.Agito;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Used to contain helper functions related to park
    /// </summary>
    public static class ParkUtilities
    {

        /// <summary>
        /// Used to create segments based on the park parameters
        /// </summary>
        public static List<CNCSegment> GenerateParkXYSegments(ParkOptions parkOption, List<IToolhead> toolHeads, int? feedrateOverride = null)
        {
            List<CNCSegment> result = new List<CNCSegment>();


            // XY Motion
            List<AxisMove> axisMotions = new List<AxisMove>();

            int feedrate = ConversionUtilities.PathUnitsToCounts(feedrateOverride ?? toolHeads[0].ParkParameters[parkOption][(int)ParkArgs.XYSpeed]);
            foreach (var toolHead in toolHeads)
            {
                Axis xAxis = (Axis)toolHead.X;
                Axis yAxis = (Axis)toolHead.Y;

                
                axisMotions.Add(new AxisMove() { Port = xAxis.PortId, TargetPosition = xAxis.ConvertToCounts(toolHead.ParkParameters[parkOption][(int)ParkArgs.X]) });
                axisMotions.Add(new AxisMove() { Port = yAxis.PortId, TargetPosition = yAxis.ConvertToCounts(toolHead.ParkParameters[parkOption][(int)ParkArgs.Y]) });
                

            }
            var parkSegment = new T1LinearMove(axisMotions, feedrate, 0);
            result.Add(parkSegment.GetSegment());

            return result;
        }
    }
}
