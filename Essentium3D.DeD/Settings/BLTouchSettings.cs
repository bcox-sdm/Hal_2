using Essentium3D.Hse.Settings;
using Essentium3D.Support.Interfaces;
using Essentium3D.Hse.Models;
using Essentium3D.Agito.Domain;

namespace Essentium3D.DeD.Settings
{
    public class BLTouchSettings : HseSerializableSettings<BLTouchSettings>
    {
        public string ComPort { get; set; } = "COM6";


    }
}