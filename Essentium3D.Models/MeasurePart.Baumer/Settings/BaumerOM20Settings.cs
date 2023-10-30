using Common.Config;

namespace MeasurePart.BaumerOm20.Settings
{
    public class BaumerOM20Settings : HseSerializableSettings<BaumerOM20Settings>
    {
        public string ComPort { get; set; } = "COM9";

        public byte SlaveAddress { get; set; } = 1;                     // Modbus address for device

        public double PartHeightSensorXOffset { get; set; } = 60.3;     // Measured from tool tip to sensor tip on Maiden.

        public double PartHeightSensorYOffset { get; set; } = -35.0;    // Measured from tool tip to sensor tip on Maiden.

        public double PartHeightSensorZOffset { get; set; } = 0;        // Measured from tool tip to sensor tip on Maiden.

    }
}