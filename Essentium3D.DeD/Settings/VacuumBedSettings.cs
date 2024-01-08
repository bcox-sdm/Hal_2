using Essentium3D.Hse.Settings.Peripherals;

namespace Essentium3D.DeD.Settings
{
    public class VacuumBedSettings : VacuumBedSettingsCommon
    {

        // AlexiE - These are not implemented yet for the 240 but they will be soon. At which point real values should be put in below. 
        public override char VaccumBedPort { get; set; } = 'R';

        public override int VaccumBedOutput { get; set; } = -10;

        public override char PressureSensorPort { get; set; } = 'R';

        public override int PressureSensorInput { get; set; } = -10;
    }
}