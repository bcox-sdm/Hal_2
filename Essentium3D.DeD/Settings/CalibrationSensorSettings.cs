using Essentium3D.Hse.Settings.Peripherals;

namespace Essentium3D.DeD.Settings
{
    public class CalibrationSensorSettings : CalibrationSensorSettingsBase<CalibrationSensorSettings>
    {
        public override char CalibrationSensorPort { get; set; } = 'D';

        public override int CalibrationSensorInput { get; set; } = 1;
    }
}