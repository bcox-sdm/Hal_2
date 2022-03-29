namespace Essentium3D.HAL.Builder.Settings
{
    public class VacuumBedSettings280 : VacuumBedSettings1
    {
        public override char VaccumBedPort { get; set; } = 'C';

        public override int VaccumBedOutput { get; set; } = 2;

        public override char PressureSensorPort { get; set; } = 'A';

        public override int PressureSensorInput { get; set; } = 5;
    }
}