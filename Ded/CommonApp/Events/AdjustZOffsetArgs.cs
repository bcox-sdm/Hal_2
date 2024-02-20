using Common.Events;
using System.Collections.Generic;

namespace CommonApp.Events
{
    public class AdjustZOffsetArgs : BaseArgs
    {
        public bool MeasureAtCurrentLocation = false;               // Measurement and set offset using current location in machine coordinates
        public double ToolOffset = double.MaxValue;                 // Use current offset
        public List<double[]> SamplePoints;

        public AdjustZOffsetArgs(double ToolOffset = double.MaxValue)      
        {
            MeasureAtCurrentLocation = true;                        // Assume measuring at current location
        }

        public AdjustZOffsetArgs(List<double[]> SamplePoints, double ToolOffset = double.MaxValue)      
        {
            this.SamplePoints = SamplePoints;
        }

        public override string Describe(string Preface = "") { return $"{Preface}Sample Points: {SamplePoints.Count}"; }
    }
}
