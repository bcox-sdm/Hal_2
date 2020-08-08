using Essentium3D.Agito.Domain.Corner;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class InitialValuesCornerConfiguration
    {
        public CornerType Type { get; set; }
        public RadiusMethod RadiusMethod { get; set; }
        public RadiusOrError RadiusOnError { get; set; }

        public int AxisAcceleration { get; set; }
        public int MinimalAngle { get; set; }

        public AxisAccelerationLimitType LimitType { get; set; }
    }
}
