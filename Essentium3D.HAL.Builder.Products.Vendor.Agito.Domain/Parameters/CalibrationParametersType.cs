namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    public class CalibrationParametersType
    {
        public double T0StartX { get; set; }
        public double T0StartY { get; set; }
        public double T0StartZ { get; set; }

        public double T1StartX { get; set; }
        public double T1StartY { get; set; }
        public double T1StartZ { get; set; }

        public bool T0IsSmallToolhead { get; set; }
        public bool T1IsSmallToolhead { get; set; }

        public double CoarseIncrement { get; set; }
        public double FineIncrement { get; set; }

        public int CoastGridN { get; set; }
        public int FineGridN { get; set; }

        public double CoarseIncrementSmall { get; set; }
        public double FineIncrementSmall { get; set; }

        public int CoastGridNSmall { get; set; }
        public int FineGridNSmall { get; set; }

        public double minZ { get; set; }
        public double refTemp { get; set; }
    }
}
