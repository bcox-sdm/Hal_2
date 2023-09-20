using Common.Config;

namespace Essentium3D.Hse.Settings
{

    public class StatusSettings : HseSerializableSettings<StatusSettings>
    {
        public virtual int StatusRefreshPeriod { get; set; } = 500;
    }
}
