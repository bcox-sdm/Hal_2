using System;
using static Essentium3D.DeD.Models.GCode.GcodeSegmentStreamer;

namespace Essentium3D.DeD.Models
{
    public class SamplingRecipe
    {
        public delegate bool RecipeComparison(Gnode.Gnode candidate, Gnode.Gnode d);

        public RecipeComparison Comparison;
        public double LastZ = 0;
        private const int MaxSamples = 10;
        private int LastSample = -1;                                   // Index of last (shortest) line in list, -1 if no lines in the list
        private Gnode.Gnode[] Samples = new Gnode.Gnode[MaxSamples + 1];
        // Keep top gnodes in descending order based on sort criteria
        // One extra element to ease edge conditions
        private bool PickRandomly;
        private Random Picker = new Random();

        public SamplingRecipe(RecipeComparison recipeComparison, bool PickRandomly = false)
        {
            this.Comparison = recipeComparison;
            this.PickRandomly = PickRandomly;
        }

        public void CheckSample(Gnode.Gnode gnode)
        {
            int i = LastSample;

            while (i >= 0)
            {
                if (Comparison(gnode, Samples[i]))
                {
                    Samples[i + 1] = Samples[i];
                    i--;
                }
                else
                {
                    break;
                }
            }
            Samples[i + 1] = gnode;
            if (LastSample < MaxSamples - 1)
            {
                LastSample++;
                LastZ = gnode.Z;
            }
        }

        public double[] SamplingPoint()
        {
            if (LastSample > 0)
            {
                int idx = PickRandomly ? Picker.Next(LastSample + 1) : 0;

                Gnode.Gnode PointToMeasure = Samples[idx];

                if (PointToMeasure != null)
                {
                    return new double[]
                        {
                            (PointToMeasure.Machine.EndPosition[0] + PointToMeasure.Machine.StartPosition[0]) / 2,
                            (PointToMeasure.Machine.EndPosition[1] + PointToMeasure.Machine.StartPosition[1]) / 2,
                            LastZ
                        };
                }
            }
            return null;
        }

        public void ResetSamples()
        {
            LastSample = -1;
        }
    }
}
