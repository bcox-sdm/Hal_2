using Common.Config;

namespace Interface_Modbus
{
    public class ModbusSettings : HseSerializableSettings<ModbusSettings>
    {
        public string ComPort { get; set; } = "COM9";

        public byte SlaveAddress { get; set; } = 1;                 // Modbus address for device
    }
}       