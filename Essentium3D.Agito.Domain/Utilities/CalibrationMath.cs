using System.Collections.Generic;
using System.Linq;
using MathNet.Numerics.LinearAlgebra;
using MathNet.Numerics.Statistics;

namespace Essentium3D.Agito.Domain.Utilities
{
    public static class CalibrationMath
    {
        public static Vector<double> colMean(Matrix<double> A)
        {
            Matrix<double> B = Matrix<double>.Build.Dense(1, A.RowCount, (i, j) => 1);

            return (B * A).Row(0) / A.ColumnCount;
        }

        public static Vector<double> rowMean(Matrix<double> A)
        {
            Matrix<double> B = Matrix<double>.Build.Dense(A.ColumnCount, 1, (i, j) => 1);

            return (A * B).Column(0) / A.RowCount;
        }

        public static (double, double) FindBarycenter(List<(double, double, double, TriggerSourceType)> samples, double thresholdPercent)
        {
            double minZ = samples.Select(p => p.Item3).Min();
            double maxZ = samples.Select(p => p.Item3).Max();
            double cutoff = maxZ - thresholdPercent * (maxZ - minZ);

            IEnumerable<(double, double, double, TriggerSourceType)> plateau = samples.Where(p => p.Item3 > cutoff).ToList();

            double meanX = plateau.Select(p => p.Item1).Mean();
            double meanY = plateau.Select(p => p.Item2).Mean();

            return (meanX, meanY);
        }
    }
}
