namespace Essentium3D.Agito.Domain.Configuration
{
    public class AxisConfiguration : AgitoSerializableSettings<AxisConfiguration>
    {
        public virtual string Port { get; set; }
        public virtual string CNCName { get; set; }
        public virtual int MaxAcceleration { get; set; }
        public virtual int MaxDeceleration { get; set; }
        public virtual int EmergencyDeceleration { get; set; }
        public virtual int MaxJerk { get; set; }
        public virtual double UserUnitsNumerator { get; set; }
        public virtual double UserUnitsDenominator { get; set; }
        public virtual double HomePosition { get; set; }
        public virtual double MinPositionLimit { get; set; }
        public virtual double MaxPositionLimit { get; set; }
        public virtual double JumpVelocity { get; set; }
        public virtual int HomeSensorInput { get; set; }
    }
}
