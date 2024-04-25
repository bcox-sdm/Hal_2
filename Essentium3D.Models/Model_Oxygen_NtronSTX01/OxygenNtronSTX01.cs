using Common;
using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Device_Modbus_Sensor;

namespace Model_Oxygen_NtronSTX01
{
    public class OxygenNtronSTX01 : ModbusSensor
    {
        private OxygenNtronSTX01Settings Settings;

        public OxygenNtronSTX01(ModelNames modelName, string configFile) : base(ModelNames.OxygenStx01Modbus, $"{configFile}-ModbusSensor")
        {
            Settings = OxygenNtronSTX01Settings.Load(configFile).Save();
        }

        protected override void InitSensor()
        {
            try
            {
                Sensor.WriteSingleCoil(2, true);                        // Turn heater on
            }
            catch (Exception e)
            {
                var msg = $"Error Initializing sensor {Name}:";
                Logger.WriteError($"{msg} {e}");
                var args = new HseEventArgs(ErrorSeverity.Critical, 5, ModelNames.OxygenStx01, $"{msg} {e.Message}");
                RaiseHseEvent(args);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="LastValue">Oxygen level in ppm</param>
        /// <returns>true if a value sample</returns>
        protected override bool MeasureSample(out double LastValue)
        {
            if (IsConnected)
            {
                try
                {
                    Sensor.WriteSingleCoil(12, true);                       // Request a sample reading
                    Thread.Sleep(100);                                      // Sensor requires a delay for reading to take place
                    ushort[] Response = Sensor.ReadHoldingRegisters(0, 2);  // Result is a 32bit IEE754 floating point number in %
                    if (Response != null)
                    {
                        byte[] bytes = new byte[] { (byte) (Response[0] & 0xff), (byte)((Response[0] >> 8) & 0xff),
                                        (byte) (Response[1] & 0xff), (byte)((Response[1] >> 8) & 0xff) };
                        LastValue = BitConverter.ToSingle(bytes, 0);
                        LastValue /= 10000.0;                                   // Convert from % to ppm

                        CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.OxygenPpm, new DoubleArgs() { D = LastValue }));
                        return true;
                    }
                }
                catch (Exception e)
                {
                    var msg = $"{Name} Error Measuring value:";
                    Logger.WriteError($"{msg} {e}");
                    var args = new HseEventArgs(ErrorSeverity.Critical, 5, ModelNames.OxygenStx01, $"{msg} {e.Message}");
                    RaiseHseEvent(args);
                }
            }
            LastValue = 0;
            return false;
        }
    }
}
