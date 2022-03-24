using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class SoftEnableSettings : HseSerializableSettings
    {
        public virtual char SoftEnablePort { get; set; } = 'C';

        public virtual int SoftEnableOutput { get; set; } = 2;
    }
}