using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class X0_240 : AxisSettingsBase<X0_240> // AxisConfiguration
    {
        public override string Port { get; set; } = "A";
        public override string CNCName { get; set; } = "X0";
        public override int MaxAcceleration { get; set; } = 10000;
        public override int MaxDeceleration { get; set; } = 10000;
        public override int EmergencyDeceleration { get; set; } = 10000;
        public override int MaxJerk { get; set; } = 5;
        public override double UserUnitsNumerator { get; set; } = 1;
        public override double UserUnitsDenominator { get; set; } = 1000;
        public override double HomePosition { get; set; } = 0.0;
        public override double MinPositionLimit { get; set; } = -1;
        public override double MaxPositionLimit { get; set; } = 500;
        public override double JumpVelocity { get; set; } = 7.5;
        public override int HomeSensorInput { get; set; } = 5;
        public override string ErrorMapType { get; set; } = "NoMapping";
    }
}