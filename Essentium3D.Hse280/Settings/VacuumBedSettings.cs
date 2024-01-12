using Essentium3D.Hse.Settings.Peripherals;

namespace Essentium3D.Hse280.Settings
{
    public class VacuumBedSettings : VacuumBedSettingsCommon
    {
        public override char VaccumBedPort { get; set; } = 'C';

        public override int VaccumBedOutput { get; set; } = 2;

        public override char PressureSensorPort { get; set; } = 'A';

        public override int PressureSensorInput { get; set; } = 5;
    }
}