using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{
    public class AgitoSettings : HseSerializableSettings<AgitoSettings>
    {
        public virtual bool DisableBulkSegments { get; set; } = false;
    }
}
