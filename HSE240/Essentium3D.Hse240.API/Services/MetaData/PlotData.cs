namespace Essentium3D.Hse240.API.Services.MetaData
{
    public class PlotData
    {
        public List<double> Points { get; set; } = new List<double>();

        public List<double> Colors { get; set; } = new List<double>();

        public double EstimatedPrintTime { get; set; } = 0;


        public Camera Camera { get; set; } = new Camera();
    }
}
