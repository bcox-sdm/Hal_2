using Common.Config;

namespace Interface_Modbus
{
    public class ModbusSettings : HseSerializableSettings<ModbusSettings>
    {
        public string BusName { get; set; }
        public string ComPort { get; set; } = "COM9";
        public int BaudRate { get; set; } = 57600;
        public byte SlaveAddress { get; set; } = 1;                 // Modbus address for device
    }
}       