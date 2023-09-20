using Common.Config;

namespace Essentium3D.DeD.Settings
{
    public class BLTouchSettings : HseSerializableSettings<BLTouchSettings>
    {
        public string ComPort { get; set; } = "COM3";


    }
}