using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class StatusSettings : HseSerializableSettings<StatusSettings>
    {
        public virtual int StatusRefreshPeriod { get; set; } = 200;
    }
}
