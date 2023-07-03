using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class VacuumBedPWMSettings : HseSerializableSettings<VacuumBedPWMSettings>
    {
        public int Frequency { get; set; } = 1000;

        public double Gain { get; set; }

        public bool IsVacuumMonitorEnabled { get; set; }

        public int Offset { get; set; }

        public double MinVacuumPressure { get; set; } = 7.0;

        public double TargetVacuumPressure { get; set; }
    }
}