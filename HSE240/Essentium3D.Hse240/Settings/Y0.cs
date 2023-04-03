using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class Y0 : AxisSettingsBase<Y0> // AxisConfiguration
    {
        public override string Port { get; set; } = "B";
        public override string CNCName { get; set; } = "Y0";
        public override int MaxAcceleration { get; set; } = 10000;
        public override int MaxDeceleration { get; set; } = 10000;
        public override int EmergencyDeceleration { get; set; } = 10000;
        public override int MaxJerk { get; set; } = 5;
        public override double UserUnitsNumerator { get; set; } = 1;
        public override double UserUnitsDenominator { get; set; } = 1000;
        public override double HomePosition { get; set; } = 0.0;
        public override double MinPositionLimit { get; set; } = -1;
        public override double MaxPositionLimit { get; set; } = 389;
        public override double JumpVelocity { get; set; } = 15;
        public override int HomeSensorInput { get; set; } = 5;
        public override MapType ErrorMapType { get; set; } = MapType.NoMapping;
        public override int InTargetTol { get; set; } = 10;
        public override int InTargetTime { get; set; } = 15;
    }
}