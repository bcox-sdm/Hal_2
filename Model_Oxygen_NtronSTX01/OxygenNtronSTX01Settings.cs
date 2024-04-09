using Common.Config;
using Device_Modbus_Sensor;

namespace Model_Oxygen_NtronSTX01
{
    public class OxygenNtronSTX01Settings : HseSerializableSettings<OxygenNtronSTX01Settings>
    {
        public ModbusSensorSettings SensorSettings { get; set; }
    }
}