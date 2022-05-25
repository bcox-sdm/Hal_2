using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{

    public class StatusSettings : HseSerializableSettings<StatusSettings>
    {
        public virtual int StatusRefreshPeriod { get; set; } = 500;
    }
}
