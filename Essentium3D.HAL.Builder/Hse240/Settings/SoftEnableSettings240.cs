using Essentium3D.Hse.Models;

namespace Essentium3D.Hse240.Settings
{
    public class SoftEnableSettings240 : HseSerializableSettings<SoftEnableSettings240>
    {
        public virtual char SoftEnablePort { get; set; } = 'C';

        public virtual int SoftEnableOutput { get; set; } = 2;
    }
}