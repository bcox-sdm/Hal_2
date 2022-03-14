using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class BeastModeSettings : HseSerializableSettings
    {
        public virtual  bool EnableBeastModeExtrusion { get; set; }

        public virtual  int JamCounterThreshold { get; set; }

        public virtual  int JamTimePeriod { get; set; }
    }
}