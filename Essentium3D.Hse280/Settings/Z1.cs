using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.Hse280.Settings
{
    public class Z1 : AxisConfiguration
    {
        public override string Port { get; set; } = "C";
        public override string CNCName { get; set; } = "Z1";
        public override int MaxAcceleration { get; set; } = 1000;
        public override int MaxDeceleration { get; set; } = 1000;
        public override int EmergencyDeceleration { get; set; } = 1000;
        public override int MaxJerk { get; set; } = 5;
        public override double UserUnitsNumerator { get; set; } = 5;
        public override double UserUnitsDenominator { get; set; } = 10000;
        public override double HomePosition { get; set; } = 600;
        public override double MinPositionLimit { get; set; } = -20;
        public override double MaxPositionLimit { get; set; } = 605;
        public override double JumpVelocity { get; set; } = 0;
        public override int HomeSensorInput { get; set; } = 4;
        public override MapType ErrorMapType { get; set; } = MapType.NoMapping;
    }
}