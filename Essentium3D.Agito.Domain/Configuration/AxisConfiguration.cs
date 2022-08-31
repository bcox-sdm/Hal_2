using Essentium3D.Agito.Domain.Interfaces;
using Essentium3D.Support.Interfaces;
using System;

namespace Essentium3D.Agito.Domain.Configuration
{
    public abstract class AxisConfigurationBase<T> : AgitoSerializableSettings<T>, IAxisConfiguration where T : class, ISerializableSettings, new()
    {
        public abstract string Port { get; set; }
        public abstract string CNCName { get; set; }
        public abstract int MaxAcceleration { get; set; }
        public abstract int MaxDeceleration { get; set; }
        public abstract int EmergencyDeceleration { get; set; }
        public abstract int MaxJerk { get; set; }
        public abstract double UserUnitsNumerator { get; set; }
        public abstract double UserUnitsDenominator { get; set; }
        public abstract double HomePosition { get; set; }
        public abstract double MinPositionLimit { get; set; }
        public abstract double MaxPositionLimit { get; set; }
        public abstract double JumpVelocity { get; set; }
        public abstract int HomeSensorInput { get; set; }
        public abstract string ErrorMapType { get; set; }
    }

    //public class AxisConfiguration : AgitoSerializableSettings<AxisConfiguration>
    //{
    //    public virtual string Port { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual string CNCName { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual int MaxAcceleration { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual int MaxDeceleration { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual int EmergencyDeceleration { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual int MaxJerk { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual double UserUnitsNumerator { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual double UserUnitsDenominator { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual double HomePosition { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual double MinPositionLimit { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual double MaxPositionLimit { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual double JumpVelocity { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual int HomeSensorInput { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //    public virtual string ErrorMapType { get => throw new Exception(OverrideError); set => throw new Exception(OverrideError); }
    //}

    /// <summary>
    /// This was used as the original axis config class before making it serializable. Left as legacy support if needed later. 
    /// </summary>
    public class AxisConfiguration
    {
        public virtual string Port {get; set;}
        public virtual string CNCName {get; set;}
        public virtual int MaxAcceleration {get; set;}
        public virtual int MaxDeceleration {get; set;}
        public virtual int EmergencyDeceleration {get; set;}
        public virtual int MaxJerk {get; set;}
        public virtual double UserUnitsNumerator {get; set;}
        public virtual double UserUnitsDenominator {get; set;}
        public virtual double HomePosition {get; set;}
        public virtual double MinPositionLimit {get; set;}
        public virtual double MaxPositionLimit {get; set;}
        public virtual double JumpVelocity {get; set;}
        public virtual int HomeSensorInput {get; set;}
        public virtual string ErrorMapType {get; set;}
        public virtual int InTargetTol { get; set; }
        public virtual int InTargetTime { get; set; }
    }
}
