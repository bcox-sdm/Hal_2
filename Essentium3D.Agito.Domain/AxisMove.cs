namespace Essentium3D.Agito.Domain
{
    public class AxisMove
    {
        public CNCAxisId Axis { get; set; }

        public int TargetPosition { get; set; }

        public int MaxAcceleration { get; set; }

    }
}
