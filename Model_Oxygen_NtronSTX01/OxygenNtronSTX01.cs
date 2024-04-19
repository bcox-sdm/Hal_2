using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Device_Modbus_Sensor;

namespace Model_Oxygen_NtronSTX01
{
    public class OxygenNtronSTX01 : ModbusSensor
    {
        private OxygenNtronSTX01Settings Settings;

        public OxygenNtronSTX01(ModelNames modelName, string configFile) : base(ModelNames.OxygenStx01Modbus, Path.Combine(configFile, "ModbusSensor"))
        {
            Settings = OxygenNtronSTX01Settings.Load(configFile).Save();
        }

        protected override void InitSensor()
        {
            Sensor.WriteSingleCoil(2, true);                        // Turn heater on
        }

        /// <summary>
        /// Measure value
        /// </summary>
        /// <returns>Oxygen level in ppm</returns>
        protected override double MeasureSample()
        {
            Sensor.WriteSingleCoil(12, true);                       // Request a sample reading
            Thread.Sleep(100);                                      // Sensor requires a delay for reading to take place
            ushort[] Response = Sensor.ReadHoldingRegisters(0, 2);  // Result is a 32bit IEE754 floating point number in %
            if (Response != null)
            {
                return 0;
            }
            else
            {
                byte[] bytes = new byte[] { (byte) (Response[0] & 0xff), (byte)((Response[0] >> 8) & 0xff),
                                        (byte) (Response[1] & 0xff), (byte)((Response[1] >> 8) & 0xff) };
                double LastValue = BitConverter.ToSingle(bytes, 0);
                LastValue /= 10000.0;                                   // Convert from % to ppm

                CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.OxygenPercent, new DoubleArgs() { D = LastValue }));
                return LastValue;
            }
        }
    }
}
