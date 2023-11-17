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
        public GcodeSegmentStreamer(string gcodeFileName, List<AgitoToolheadBase> toolheads, CncSettingsCommon cncParameters, 
                                    IBedSettings bedParameters, LaserSettings laserSettings, Dictionary<string, ICode> codes, bool attachToPrint = false) 
                                        : base(gcodeFileName, toolheads, cncParameters, bedParameters, codes, attachToPrint)
        {
            _converter = new AgitoConverter(toolheads, cncParameters, bedParameters, laserSettings, codes);

            CreateInitialPrintSegments();
        }

        private const double LayerZTolerance = 0.05;
        private double LastZ = 0;
        private const int MaxLines = 10;
        private int LineIdx = -1;                                   // Index of last (shortest) line in list, -1 if no lines in the list
        private Gnode.Gnode[] TopLines = new Gnode.Gnode[MaxLines + 1];
        // Keep top MaxLines longest lines in descending order based on length
        // One extra element to ease edge conditions below

        protected override void RecordSamplePoints(Gnode.Gnode gnode)
        {
            if (gnode.IsPrintMove)
            {
                int i = LineIdx;

                while (i >= 0)
                {
                    if (gnode.Y < TopLines[i].Y)
                    {
                        TopLines[i + 1] = TopLines[i];
                        i--;
                    }
                    else
                    {
                        break;
                    }
                }
                TopLines[i + 1] = gnode;
                if (LineIdx < MaxLines - 1)
                {
                    LineIdx++;
                    LastZ = gnode.Z;
                }
                //while (i >= 0)
                //{
                //    if (gnode.Length > TopLines[i].Length)
                //    {
                //        TopLines[i + 1] = TopLines[i];
                //        i--;
                //    }
                //    else
                //    {
                //        break;
                //    }
                //}
                //TopLines[i + 1] = gnode;
                //if (LineIdx < MaxLines - 1)
                //{
                //    LineIdx++;
                //    LastZ = gnode.Z;
                //}
            }
        }

        private Random Picker = new Random();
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
        public override double[] SamplingPoint(bool PickRandomly)
        {
            if (LineIdx < 0)
                return null;

            int idx = PickRandomly ? Picker.Next(LineIdx + 1) : 0;

            double[] result = null;

            Gnode.Gnode PointToMeasure = TopLines[idx];

            if (PointToMeasure != null)
            {
                result = new double[]
                    {
                        (PointToMeasure.Machine.EndPosition[0] + PointToMeasure.Machine.StartPosition[0]) / 2,
                        (PointToMeasure.Machine.EndPosition[1] + PointToMeasure.Machine.StartPosition[1]) / 2,
                        LastZ
                    };
            }

            LineIdx = -1;
            return result;
        }
    }
}
