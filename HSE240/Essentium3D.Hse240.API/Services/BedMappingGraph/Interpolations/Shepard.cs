namespace Essentium3D.Hse240.API.Services.BedMappingGraph.Interpolations
{
    public class Shepard
    {
        public static int ShepardPower { get; set; } = 4;
        public static double[,] Process(List<double[]> knownVectors,int PlotWidth, int PlotHeight)
        {
            double?[,] vectors = new double?[PlotWidth, PlotHeight];

            double[,] weights = new double[PlotWidth, PlotHeight];

            for (int x = 0; x < PlotWidth; x++)
            {
                for (int y = 0; y < PlotHeight; y++)
                {
                    if (x == 0 && y == 0) continue; // Skip distance of zero
                    double weight = Math.Sqrt(x * x + y * y);
                    weight = Math.Pow(weight, ShepardPower); // Power = 3
                    weights[x, y] = 1 / weight;
                }
            }

            // For each null-vector
            for (int x = 0; x < PlotWidth; x++)
            {
                for (int y = 0; y < PlotHeight; y++)
                {
                    if (vectors[x, y].HasValue) continue;
                    // Go through all known vectors and calculate each weight:
                    double totalWeight = 0;
                    double totalU = 0;
                    foreach (double[] v in knownVectors)
                    {
                        int dx = Math.Abs((int)v[0] - x);
                        int dy = Math.Abs((int)v[1] - y);
                        double weight = 0;
                        if (weights.GetLength(0) > dx && weights.GetLength(1) > dy)
                        {
                            weight = weights[dx, dy];
                        }
                        totalU += weight * v[2];
                        totalWeight += weight;
                    }
                    vectors[x, y] = totalU / totalWeight;
                }
            }

            double[,] Result = new double[PlotWidth, PlotHeight];
            for (int x = 0; x < PlotWidth; x++)
            {
                for (int y = 0; y < PlotHeight; y++)
                {
                    Result[x, y] = vectors[x, y].Value;
                }
            }
            return Result;
        }
    }
}
