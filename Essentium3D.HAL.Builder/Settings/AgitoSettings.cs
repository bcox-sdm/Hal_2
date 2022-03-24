using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class AgitoSettings : HseSerializableSettings
    {
        public virtual bool DisableBulkSegments { get; set; } = false;
    }
}
