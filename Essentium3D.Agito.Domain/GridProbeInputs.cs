using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Domain
{
    public class GridProbeInputs
    {
        public (double, double, double) startCord;
        public (double, double) increments;
        public (int, int) nxn;
        public int nSamples = 1;
        public double minZ = -1;
        public int toolHead = -1;
        public bool dumpToCsv = false;
        public string filenamePrefix = "";
        public bool inPlanarization = false;

    }
}
