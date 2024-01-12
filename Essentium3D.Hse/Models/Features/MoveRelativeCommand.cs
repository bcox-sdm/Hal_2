namespace Essentium3D.Hse.Models.Features
{
    public struct MoveRelativeCommand
    {
        public double X, Y, Z;
        public double XYSpeed;
        public double ZSpeed;

        public MoveRelativeCommand(double x, double y)
        {
            X = x;
            Y = y;
            Z = 0;
            XYSpeed = 0;
            ZSpeed = 0;
        }

        public MoveRelativeCommand(double x, double y, double z, double xySpeed = 0, double zSpeed = 0) : this(x, y)
        {
            Z = z;
            XYSpeed = xySpeed;
            ZSpeed = zSpeed;
        }

    }
}
