using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class EventSettings : HseSerializableSettings<EventSettings>
    {
        public virtual int EventRefreshPeriod { get; set; } = 100;

        public virtual bool EnableVersionCheck { get; set; } = true;

        public virtual double TimeOut_ResetPrograms { get; set; } = 8000;
    }
}
