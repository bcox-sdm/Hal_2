using Common.Config;
using CommonNet6.Interfaces;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Configuration;
using Newtonsoft.Json.Converters;
using System.Text.Json.Serialization;

namespace CommonNet6.Settings
{
    public abstract class AxisSettingsBase<T> : HseSerializableSettings<T>, IAxisSettings where T : class, ISerializableSettings, new()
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

        [JsonConverter(typeof(StringEnumConverter))]
        public abstract MapType ErrorMapType { get; set; }
        public abstract int InTargetTol { get; set; }
        public abstract int InTargetTime { get; set; }


        public virtual AxisConfiguration Cast()
        {
            return new AxisConfiguration()
            {
                CNCName = CNCName,
                MinPositionLimit = MinPositionLimit,
                EmergencyDeceleration = EmergencyDeceleration,
                ErrorMapType = ErrorMapType,
                HomePosition = HomePosition,
                HomeSensorInput = HomeSensorInput,
                JumpVelocity = JumpVelocity,
                MaxAcceleration = MaxAcceleration,
                MaxDeceleration = MaxDeceleration,
                MaxJerk = MaxJerk,
                MaxPositionLimit = MaxPositionLimit,
                Port = Port,
                UserUnitsDenominator = UserUnitsDenominator,
                UserUnitsNumerator = UserUnitsNumerator,
                InTargetTol = InTargetTol,
                InTargetTime = InTargetTime,
            };
        }
    }
}
