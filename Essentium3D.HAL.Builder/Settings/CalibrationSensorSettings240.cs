using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse240.Settings
{
    public class CalibrationSensorSettings240 : CalibrationSensorSettingsBase<CalibrationSensorSettings240>
    {
        public override char CalibrationSensorPort { get; set; } = 'C';

        public override int CalibrationSensorInput { get; set; } = 5;
    }
}