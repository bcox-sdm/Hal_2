using Common.Config;

namespace CommonApp.Events
{
    public class ProductSettings : HseSerializableSettings<ProductSettings>
    {
        public enum PartHeightSensors
        {
            Undefined = 0,
            BLTouch,
            BaumerOM20
        }

        public bool IsDebugLogging { get; set; } = true;
        public PartHeightSensors PartHeightSensor { get; set; } = PartHeightSensors.BLTouch;
        public bool LowLevelO2SensorPresent { get; set; } = true;
    }
}
