using Common.Config;

namespace Essentium3D.Hse.Settings.Peripherals
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class SafetyDoorSettings : HseSerializableSettings<SafetyDoorSettings>
    {
        public bool OpenIsHigh = false;
    }
}
