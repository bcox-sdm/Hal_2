using Common.Events;
using System.Collections.Generic;

namespace CommonApp.Events
{
    public class AdjustZOffsetArgs : BaseArgs
    {
        public bool CheckHeightVariation = true;                    // Check height variation from last measure done
                                                                    // If variation is too high, measurement will be flagged as a critical error
        public List<double[]> SamplePoints = null;                  // If no SamplePoints specified, routine will measure at the current location

        public AdjustZOffsetArgs(List<double[]> SamplePoints)      
        {
            this.SamplePoints = SamplePoints;
        }

        public AdjustZOffsetArgs(List<double[]> samplePoints, bool checkHeightVariation)      
        {
            SamplePoints = samplePoints;
            CheckHeightVariation = checkHeightVariation;
        }

        public override string Describe(string Preface = "") { return $"{Preface}Sample Points: {SamplePoints.Count}"; }
    }
}
