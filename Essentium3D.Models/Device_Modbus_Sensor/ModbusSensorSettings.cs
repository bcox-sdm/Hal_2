using Common.Config;
using Interface_Modbus;

namespace Device_ModbusSensor
{
    public class ModbusSensorSettings : HseSerializableSettings<ModbusSensorSettings>
    {
        public ModbusSettings ModBus { get; set; }
        public string EventToSend { get; set; } = "Oxygenppm";          // String name of event to send with current sensor value when sampled
        public string MeasuredQuantity { get; set; } = "Oxygen";        // Name of quantity being measured, e.g. DewPoint, Oxygen, etc.
        public string MeasurementUnits { get; set; } = "ppm";           // Units of measurment, e.g. C, %, etc.

        public int Interval { get; set; } = 1000;                       // Sampling interval (milliseconds) 

        public double WarningHighLevel { get; set; } = 3;
        public int WarningTime { get; set; } = 30000;                   // Time (milliseconds) above warning level before warning sounds.
                                                                        // If the measured quantity goes below the warning level before this time elapses, the user will not be notified, but the warning excursion will be logged

        public double ShutDownHighLevel { get; set; } = 5;              // Shutdown trigger level
        public int ShutdownTime { get; set; } = 30000;                  // Time (milliseconds) above shutdown level before actual shutdown
                                                                        // If the measured quantity goes below the shutdown level before this time elapses, the machine will not shut down, but the shutdown excursion will be logged
                                                                        // If the level rises above the shutdown level the user will be notified with a warning regardless of whether or not the WarningTime has elapsed
    }
}