using Essentium3D.Agito.Core;
using Essentium3D.Agito.Core.Segments;
using Essentium3D.Agito.Core.Segments.Factory;
using Essentium3D.Agito.Domain;
using Essentium3D.Gnode;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Essentium3D.Hse240.Models
{
    /// <summary>
    /// Cleaning Routine: 
    /// G12: Both heads perform cleaning routine
    /// G12 T[0-9]: Selected T[0-9] performs cleaning routine
    /// </summary>
    public class Gcode12_240 : Gcode
    {
        private readonly GnodeFactory _gnodeFactory = new GnodeFactory();

        protected override List<CNCSegment> _convert(Gnode.Gnode node, List<AgitoToolheadBase> toolHeads, IConversionStateHse conversionState)
        {
            // Create dictionary of Tcodes that can be iterated over so we can switch to the wiping head.  
            var T0 = new Tcode0_240();
            var T1 = new Tcode1_240();
            Dictionary<int, ICodeHse> tCodes = new Dictionary<int, ICodeHse>();
            tCodes.Add(0, T0);
            tCodes.Add(1, T1);

            var cs = conversionState as ConversionStateBase;
            List<CNCSegment> result = new List<CNCSegment>();
            GCodeUtilities gCodeUtilites = new GCodeUtilities();

            int wipeID = (int)(node.Arguments.ContainsKey('S') ? node.Arguments['S'] : 0);

            if (conversionState.IsLastZMotion) //Check if last is Z Motion
            {
                //Recover Path Vector Parameters
                result.Add(CNCSegmentTypes.Get_T5_SetVectorParameter(conversionState.CNCParameters.AgitoInternalFeedRateOverride,
                                                                toolHeads[0].X.ConvertToCounts(conversionState.CNCParameters.PathAcceleration),
                                                                toolHeads[0].X.ConvertToCounts(conversionState.CNCParameters.PathDeceleration),
                                                                (JerkType)conversionState.CNCParameters.PathJerk));

                conversionState.IsLastZMotion = false;
            }


            if (node.Arguments.ContainsKey('T')) // Specific head is selected
            {
                AgitoToolheadBase toolHead = toolHeads[(int)node.Arguments['T']];

                // Need to create a gnode for the Tcommand otherwise it will try and feed a G12 to a Tcommand. 
                Gnode.Gnode tnode = _gnodeFactory.CreateGnode($"T{(int)toolHead.ID}");

                // Swap tool to same head commanded for wipes.
                List<CNCSegment> tSegments = tCodes[toolHead.GetId()].Convert(tnode, toolHeads, conversionState);
                result.AddRange(tSegments);

                var xAxis = toolHead.X;
                var yAxis = toolHead.Y;

                WipeParameters wp = GetWipeParameters(wipeID, toolHead);

                AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                Register registerExtRatio = eAxis.CncRatio;
                gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, cs);

                foreach (double[] move in wp.wipeMoves)
                {
                    List<AxisMove> axisMotions = new List<AxisMove>();
                    axisMotions.Add(new AxisMove() { Port = (xAxis as AgitoMainAxis).PortId, TargetPosition = xAxis.ConvertToCounts(wp.wipePosition[0] + move[0]) });
                    axisMotions.Add(new AxisMove() { Port = (yAxis as AgitoMainAxis).PortId, TargetPosition = yAxis.ConvertToCounts(wp.wipePosition[1] + move[1]) });
                    T1LinearMove newSegment = new T1LinearMove(axisMotions, xAxis.ConvertToCounts(wp.wipeFeedrate), xAxis.ConvertToCounts(wp.wipeFeedrate));
                    result.Add(newSegment.GetSegment());
                }
                result.Last().EndVelocity = 0;
            }
            else // All Heads move
            {
                //AgitoToolheadBase toolHead = toolHeads[(int)node.Arguments['T']];

                foreach (var toolHead in toolHeads)
                {
                    // Need to create a gnode for the Tcommand otherwise it will try and feed a G12 to a Tcommand. 
                    Gnode.Gnode tnode = _gnodeFactory.CreateGnode($"T{(int)toolHead.ID}");

                    // Swap tool to same head commanded for wipes.
                    List<CNCSegment> tSegments = tCodes[toolHead.GetId()].Convert(tnode, toolHeads, conversionState);
                    result.AddRange(tSegments);

                    var xAxis = toolHead.X;
                    var yAxis = toolHead.Y;

                    WipeParameters wp = GetWipeParameters(wipeID, toolHead);

                    AgitoExtruder eAxis = (AgitoExtruder)toolHead.Extruder;
                    Register registerExtRatio = eAxis.CncRatio;
                    gCodeUtilites.SetERatio(result, registerExtRatio, 0, (int)toolHead.ID, cs);

                    foreach (double[] move in wp.wipeMoves)
                    {

                        List<AxisMove> axisMotions = new List<AxisMove>();
                        axisMotions.Add(new AxisMove() { Port = (xAxis as AgitoMainAxis).PortId, TargetPosition = xAxis.ConvertToCounts(wp.wipePosition[0] + move[0]) });
                        axisMotions.Add(new AxisMove() { Port = (yAxis as AgitoMainAxis).PortId, TargetPosition = yAxis.ConvertToCounts(wp.wipePosition[1] + move[1]) });
                        T1LinearMove newSegment = new T1LinearMove(axisMotions, xAxis.ConvertToCounts(wp.wipeFeedrate), xAxis.ConvertToCounts(wp.wipeFeedrate));
                        result.Add(newSegment.GetSegment());
                    }
                    result.Last().EndVelocity = 0;
                }

            }

            return result;
        }
        public class WipeParameters
        {
            public double[] wipePosition;
            public double wipeFeedrate;
            public List<double[]> wipeMoves;
        }

        public WipeParameters GetWipeParameters(int wipeID, AgitoToolheadBase toolHead)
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

        public List<CNCSegment> GenerateWipeSegments(int wipeID, List<AgitoToolheadBase> toolHeads)
        {
            List<CNCSegment> result = new List<CNCSegment>();

            List<AgitoToolheadBase> tools = (from toolhead in toolHeads select toolhead).ToList();

            WipeParameters wp_test = GetWipeParameters(wipeID, tools[0]);
            double feedrateMultiplier = 1.0 / Math.Sqrt(1.0 / tools.Count);
            int wipeFeedrateCounts = tools[0].X.ConvertToCounts(wp_test.wipeFeedrate * feedrateMultiplier);

            for (int i = 0; i < tools[0].WipeMoves[(WipeOptions)wipeID].Count; ++i)
            {
                List<AxisMove> axisMotions = new List<AxisMove>();

                foreach (AgitoToolheadBase toolHead in tools)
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
