using Common.Config;

namespace Essentium3D.Hse.Settings.Peripherals
{
    public class VacuumBedSettingsCommon : HseSerializableSettings<VacuumBedSettingsCommon>
    {
        public virtual char VaccumBedPort { get; set; } = 'C';

        public virtual int VaccumBedOutput { get; set; } = 2;

        public virtual char PressureSensorPort { get; set; } = 'A';

        public virtual int PressureSensorInput { get; set; } = 5;
    }
}