using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class EventSettingsCommon : HseSerializableSettings<EventSettingsCommon>
    {
        public virtual int EventRefreshPeriod { get; set; } = 100;

        public virtual bool EnableVersionCheck { get; set; } = true;
    }
}
