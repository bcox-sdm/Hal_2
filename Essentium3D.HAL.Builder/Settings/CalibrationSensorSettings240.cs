namespace Essentium3D.HAL.Builder.Settings
{
    public class CalibrationSensorSettings240 : CalibrationSensorSettingsBase<CalibrationSensorSettings240>
    {
        public override char CalibrationSensorPort { get; set; } = 'C';

        public override int CalibrationSensorInput { get; set; } = 5;
    }
}