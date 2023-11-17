using Essentium3D.DeD.Settings;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using System;
using System.Collections.Generic;

namespace Essentium3D.DeD.Models
{
    public class GcodeSegmentStreamer : GcodeSegmentStreamerBase
    {
        public delegate bool RecipeComparison(Gnode.Gnode candidate, Gnode.Gnode d);

        // Longest line
        //    if (gnode.Length > TopLines[i].Length)
        // Least Y (6:00 position)
        //    if (gnode.Y<TopLines[i].Y)

        private SamplingRecipe[] Recipes = new SamplingRecipe[4];

        public GcodeSegmentStreamer(string gcodeFileName, List<AgitoToolheadBase> toolheads, CncSettingsCommon cncParameters, 
                                    IBedSettings bedParameters, LaserSettings laserSettings, Dictionary<string, ICode> codes, bool attachToPrint = false) 
                                        : base(gcodeFileName, toolheads, cncParameters, bedParameters, codes, attachToPrint)
        {
            _converter = new AgitoConverter(toolheads, cncParameters, bedParameters, laserSettings, codes);

            Recipes[0] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.X > Existing.X; });    // 3:00 position
            Recipes[1] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.Y > Existing.Y; });    // 12:00
            Recipes[2] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.X < Existing.X; });    // 9:00
            Recipes[3] = new SamplingRecipe((Gnode.Gnode Candidate, Gnode.Gnode Existing) => { return Candidate.Y > Existing.Y; });    // 6:00

            CreateInitialPrintSegments();
        }

        protected override void RecordSamplePoints(Gnode.Gnode gnode)
        {
            if (gnode.IsPrintMove)
            {
                foreach( SamplingRecipe Recipe in Recipes)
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
        /// <param name="PickRandomly">true if to pick randomly, returns longest line if not random</param>
        /// <returns>x,y coordinates to measure part height, Z is ideal height for this layer</returns>
        /// 
        public override List<double[]> SamplingPoint()
        {
            var result = new List<Double[]>();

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
