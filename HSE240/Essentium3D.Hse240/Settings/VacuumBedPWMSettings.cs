using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class VacuumBedPWMSettings : HseSerializableSettings<VacuumBedPWMSettings>
    {
        public int Frequency { get; set; } = 1000;
    }
}