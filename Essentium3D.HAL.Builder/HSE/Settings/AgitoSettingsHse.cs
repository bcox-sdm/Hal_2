using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{
    public class AgitoSettingsHse : HseSerializableSettings<AgitoSettingsHse>
    {
        public virtual bool DisableBulkSegments { get; set; } = false;
    }
}
