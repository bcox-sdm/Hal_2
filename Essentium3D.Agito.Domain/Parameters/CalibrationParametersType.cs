namespace Essentium3D.Agito.Domain.Parameters
{
    public class CalibrationParametersType
    {
        public double T0StartX { get; }
        public double T0StartY { get; }
        public double T0StartZ { get; }

        public double T1StartX { get; }
        public double T1StartY { get; }
        public double T1StartZ { get; }

        public bool T0IsSmallToolhead { get; }
        public bool T1IsSmallToolhead { get; }

        public double CoarseIncrement { get; }
        public double FineIncrement { get; }

        public int CoastGridN { get; }
        public int FineGridN { get; }

        public double CoarseIncrementSmall { get; }
        public double FineIncrementSmall { get; }

        public int CoastGridNSmall { get; }
        public int FineGridNSmall { get; }

        public double minZ { get; }
        public double refTemp { get; }
    }
}
