using Common.Config;

namespace CommonNet6.Settings
{

    public class StatusSettings : HseSerializableSettings<StatusSettings>
    {
        public virtual int StatusRefreshPeriod { get; set; } = 500;
    }
}
