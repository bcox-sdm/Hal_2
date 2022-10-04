using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Algorithms.BedLeveling
{
    public static class ABLConfigurator
    {
        /// <summary>
        /// Get five points from <paramref name="p0"/> being bottom left corner, and <paramref name="p1"/> being upper right Corner
        /// </summary>
        /// <param name="p0"></param>
        /// <param name="p1"></param>
        /// <returns></returns>
        public static List<double[]> Get5PointsFromCorners(double[] p0, double[] p1)
        {
            try
            {

                var points = new List<double[]>
                {
                new double[]{p0[0], p0[1], 0 },   // x0,y0
                new double[]{p1[0], p0[1], 0 }, // bottomRight	= x1,y0
                new double[]{0.5*(p0[0] + p1[0]) , 0.5*(p0[1] + p1[1]), 0}, // center	(x0+x1)/2,(y0+y1)/2
                new double[]{p0[0], p1[1], 0 }, //upper left 	= x0, y1
                new double[]{p1[0], p1[1], 0 }, // x1,y1
                };

                return points;
            }
            catch (Exception)
            {
                throw;
            }


        }
    }
}
