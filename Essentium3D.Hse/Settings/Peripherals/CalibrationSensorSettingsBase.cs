using Common.Config;

namespace Essentium3D.Hse.Settings.Peripherals
{
    public abstract class CalibrationSensorSettingsBase<T> : HseSerializableSettings<T> where T : class, ISerializableSettings, new()
    {
        public abstract char CalibrationSensorPort { get; set; }
        public abstract int CalibrationSensorInput { get; set; }
    }
}