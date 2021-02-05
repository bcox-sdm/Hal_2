using System;
using System.Linq;
using System.Collections.Generic;
using MathNet.Numerics.LinearAlgebra;

namespace Essentium3D.Agito.Domain
{
    public class GridProbeResult
    {
        // ProbeMatrix is a Matrix<double> where the
        // rows correlate to increments in X and
        // columns correlate to increments in Y
        public Matrix<double> ProbeMatrix { set; get; }
        public List<(double, double, double)> ProbeList { set; get; }
        public bool Aborted { set; get; }

        /// <summary>
        /// Outputs double array as expected by MapTable[] after conversion to user units
        /// Row major array will be int the format of Z samples for the points in order:
        /// [(x0, y0), (x0, y1), (x0, y2), ... , (x0, yn), (x1, y0), ... ]
        /// </summary>
        /// <param name="triggerDistance"></param>
        /// <returns></returns>
        public int[] ToErrorMapTableArray(double triggerDistance = 0.0)
        {
            ProbeMatrix += triggerDistance;
            ProbeMatrix *= 1000; // Puts the values in counts
            double[] rowMajor = ProbeMatrix.ToRowMajorArray();
            //int[] ProbeMatCnts =
            return rowMajor.Select(d => (int)d).ToArray();
            //return ProbeMatrix.ToRowMajorArray();
        }

        public void SendErrMapToController()
        {
            if((ProbeMatrix.RowCount*ProbeMatrix.ColumnCount) > 2000)
            {
                // Message: Grid must not have more than 2000 points.
            }

        }
    }
}