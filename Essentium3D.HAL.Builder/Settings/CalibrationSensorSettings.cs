using Essentium3D.HAL.Builder.Models;

namespace Essentium3D.HAL.Builder.Settings
{
    public class CalibrationSensorSettings : HseSerializableSettings
    {
        public virtual char CalibrationSensorPort { get; set; } = 'C';

        public virtual int CalibrationSensorInput { get; set; } = 5;
    }
}