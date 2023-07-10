using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class VacuumBedPWMSettings : HseSerializableSettings<VacuumBedPWMSettings>
    {
        public int Frequency { get; set; } = 1000;

        public double Gain { get; set; } = 0.05;

        public bool IsVacuumMonitorEnabled { get; set; } = true;

        public int Offset { get; set; } = -2500;

        public double MinVacuumPressure { get; set; } = -70.0; // Vacuum pressure in kPa
    }
}