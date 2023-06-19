using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class SafetyDoorSettings : HseSerializableSettings<SafetyDoorSettings>
    {
        public bool OpenIsHigh = false;
    }
}
