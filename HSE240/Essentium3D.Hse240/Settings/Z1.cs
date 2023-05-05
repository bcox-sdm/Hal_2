using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class Z1 : AxisSettingsBase<Z1>// AxisConfiguration
    {
        public override string Port { get; set; } = "C";
        public override string CNCName { get; set; } = "Z1";
        public override int MaxAcceleration { get; set; } = 5000;
        public override int MaxDeceleration { get; set; } = 5000;
        public override int EmergencyDeceleration { get; set; } = 5000;
        public override int MaxJerk { get; set; } = 5;
        public override double UserUnitsNumerator { get; set; } = 1;
        public override double UserUnitsDenominator { get; set; } = 1000;
        public override double HomePosition { get; set; } = 369.5;
        public override double MinPositionLimit { get; set; } = -1;
        public override double MaxPositionLimit { get; set; } = 372;
        public override double JumpVelocity { get; set; } = 0.0;
        public override int HomeSensorInput { get; set; } = 4;
        public override MapType ErrorMapType { get; set; } = MapType.NoMapping;
        public override int InTargetTol { get; set; } = 10;
        public override int InTargetTime { get; set; } = 15;
    }
}