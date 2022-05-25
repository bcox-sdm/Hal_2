using Essentium3D.Hse.Models;

namespace Essentium3D.Hse.Settings
{
    public class VacuumBedSettings : HseSerializableSettings<VacuumBedSettings>
    {
        public virtual char VaccumBedPort { get; set; } = 'C';

        public virtual int VaccumBedOutput { get; set; } = 2;

        public virtual char PressureSensorPort { get; set; } = 'A';

        public virtual int PressureSensorInput { get; set; } = 5;
    }
}