using Essentium3D.Support.Models;
using System.Dynamic;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Agito.Domain.Configuration
{
    public class AxisConfiguration : hseserializablesettings
    {
        public string Port { get; set; }
        public string CNCName { get; set; }
        public int MaxAcceleration { get; set; }

        public int MaxDeceleration { get; set; }

        public int EmergencyDeceleration { get; set; }

        public int MaxJerk { get; set; }
        public double UserUnitsNumerator { get; set; }
        public double UserUnitsDenominator { get; set; }
        public double HomePosition { get; set; }
        public double MinPositionLimit { get; set; }
        public double MaxPositionLimit { get; set; }
        public double JumpVelocity { get; set; }
        public int HomeSensorInput { get; set; }
    }
}
