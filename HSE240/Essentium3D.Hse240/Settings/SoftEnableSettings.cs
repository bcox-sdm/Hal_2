using Common.Config;

namespace Essentium3D.Hse240.Settings
{
    public class SoftEnableSettings : HseSerializableSettings<SoftEnableSettings>
    {
        public virtual char SoftEnablePort { get; set; } = 'C';

        public virtual int SoftEnableOutput { get; set; } = 2;
    }
}