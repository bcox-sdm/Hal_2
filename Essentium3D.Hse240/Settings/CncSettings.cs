using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class CncSettings : CncSettingsCommon
    {
        public new CncSettings Copy()
        {
            return base.Copy() as CncSettings;
        }
    }
}
