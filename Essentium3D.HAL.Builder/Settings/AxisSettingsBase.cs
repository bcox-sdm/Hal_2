using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.HAL.Builder.Models;
using Essentium3D.Support.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Settings
{
    public abstract class AxisSettingsBase<T> : HseSerializableSettings<T>, IAxisSettingsBase where T : class, ISerializableSettings, new()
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
}
