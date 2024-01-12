using Common.Config;

namespace CommonNet6.Settings
{
    public class AgitoSettings : HseSerializableSettings<AgitoSettings>
    {
        public virtual bool DisableBulkSegments { get; set; } = false;
    }
}
