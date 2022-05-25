using Essentium3D.Hse.Models;

namespace Essentium3D.Hse280.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class BeastModeSettings280 : HseSerializableSettings<BeastModeSettings280>
    {
        public virtual bool EnableBeastModeExtrusion { get; set; } = true;

        public virtual int JamCounterThreshold { get; set; } = 8;

        public virtual int JamTimePeriod { get; set; } = 12000;
    }
}