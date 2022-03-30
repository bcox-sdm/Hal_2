using System;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class AxisConfiguration : AgitoSerializableSettings<AxisConfiguration>
    {
        public virtual string Port { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual string CNCName { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual int MaxAcceleration { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual int MaxDeceleration { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual int EmergencyDeceleration { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual int MaxJerk { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual double UserUnitsNumerator { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual double UserUnitsDenominator { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual double HomePosition { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual double MinPositionLimit { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual double MaxPositionLimit { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual double JumpVelocity { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual int HomeSensorInput { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
        public virtual string ErrorMapType { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    }
}
