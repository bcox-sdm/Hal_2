using Essentium3D.Hse.Settings;

namespace Essentium3D.Hse280.Settings
{
    public class CalibrationSensorSettings280 : CalibrationSensorSettingsBase<CalibrationSensorSettings280>
    {
        public override char CalibrationSensorPort { get; set; } = 'C';

        public override int CalibrationSensorInput { get; set; } = 5;
    }
}