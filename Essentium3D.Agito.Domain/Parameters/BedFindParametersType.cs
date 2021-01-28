using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain.Parameters
{
    public class BedFindParametersType
    {
        public string BedLevelPointsFilePath {get; set;}
        public string BedLevelResultsFilePath { get; set; }
        public string BedPlaneResultsFilePathH0 { get; set; }
        public string BedPlaneResultsFilePathH1 { get; set; }

        public double BedLevelingErrorLimit { get; set; }
        public double MaxBedLevelingIterations { get; set; }
        public double BedLevelingZSpeed { get; set; }
        public double BedLevelingXYSpeed { get; set; }
        public double BedLevelingZSafeDistance { get; set; }
        public double MaxZOffsetLimit { get; set; }
        public double MaxPhaseLimit { get; set; }

        public float[] z1ScrewCrdnts { get; set; }
        public float[] z2ScrewCrdnts { get; set; }
        public float[] z3ScrewCrdnts { get; set; }
        public float[] h0inScrewCrdnts { get; set; }

        public double T0StartX { get; set; }
        public double T0StartY { get; set; }
        public double T0StartZ { get; set; }

        public double T1StartX { get; set; }
        public double T1StartY { get; set; }
        public double T1StartZ { get; set; }
        public double IncrementX { get; set; }
        public double IncrementY { get; set; }
        public int[] GridN { get; set; }

        public double minZ { get; set; }
    }
}
