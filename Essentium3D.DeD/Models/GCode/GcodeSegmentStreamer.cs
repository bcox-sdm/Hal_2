using CommonNet6.Settings;
using Essentium3D.DeD.Settings;
using Essentium3D.Hse.Interfaces.Cnc;
using Essentium3D.Hse.Interfaces.Settings;
using Essentium3D.Hse.Interfaces.ToolHeads;
using Essentium3D.Hse.Models.Agito;
using Essentium3D.Hse.Models.Gcode;
using System;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models.GCode
{
    public class GcodeSegmentStreamer : GcodeSegmentStreamerBase
    {
        public delegate bool RecipeComparison(Gnode.Gnode candidate, Gnode.Gnode d);

        // Longest line
        //    if (gnode.Length > TopLines[i].Length)
        // Least Y (6:00 position)
        //    if (gnode.Y<TopLines[i].Y)

        private SamplingRecipe[] Recipes = new SamplingRecipe[4];

        public GcodeSegmentStreamer(string gcodeFileName, List<IToolhead> toolheads, CncSettingsCommon cncParameters
                                    , LaserSettings laserSettings, Dictionary<string, ICode> codes, bool attachToPrint = false)
                                        : base(gcodeFileName, toolheads, cncParameters, codes, attachToPrint)
        {
            _converter = new DeDAgitoConverter(toolheads, cncParameters, laserSettings, codes);

            Recipes[0] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.X > Existing.X; });    // 3:00 position
            Recipes[1] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.Y > Existing.Y; });    // 12:00
            Recipes[2] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.X < Existing.X; });    // 9:00
            Recipes[3] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.Y < Existing.Y; });    // 6:00

            CreateInitialPrintSegments();
        }

        protected override void RecordSamplePoints(Gnode.Gnode gnode)
        {
            if (gnode.IsPrintMove)
            {
                foreach (SamplingRecipe Recipe in Recipes)
                    Recipe.CheckSample(gnode);
            }
        }

        /// <summary>
        /// Return x,y coordinates for measuring and ideal height (z) 
        /// 
        /// Call at the end of each layer to return sampling point.
        ///     Will automatically reset for next layer
        /// </summary>
        ///
        /// <returns>For each define recipe, returns x,y coordinates to measure part height, Z is ideal height for this layer, null if no points</returns>
        /// 
        public override List<double[]> SamplingPoint()
        {
            var result = new List<double[]>();

            foreach (SamplingRecipe Recipe in Recipes)
            {
                var NewPoint = Recipe.SamplingPoint();
                if (NewPoint != null)
                    result.Add(NewPoint);
                Recipe.ResetSamples();
            }

            return result;
        }
    }

}
