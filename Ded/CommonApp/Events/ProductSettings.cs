using Common.Config;

namespace CommonApp.Events
{
    public class ProductSettings : HseSerializableSettings<ProductSettings>
    {
        public enum PartHeightSensors
        {
            BLTouch = 1,
            BaumerOM20
        }

        public PartHeightSensors PartHeightSensor { get; set; } = PartHeightSensors.BLTouch;
    }
}
