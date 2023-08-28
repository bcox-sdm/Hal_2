using Common.Events;

namespace CommonApp.Events
{
    public enum eSafetyStatus : byte
    {
        Unknown = 0,
        Normal = 1,
        OpenThermalFuse = 2,
        OpenThermostat = 3,
        OpenFrontDoor = 4,
        OpenLid = 5,
        OpenEStop = 6
    }

    public class SafetyStatusArgs : BaseArgs
    {
        public eSafetyStatus SafetyStatus;

        public SafetyStatusArgs(eSafetyStatus SafetyStatus)
        {
            this.SafetyStatus = SafetyStatus;
        }

        public override string Describe(string Preface = "") { return Preface + "SafetyStatus: " + SafetyStatus; }
    }
}
