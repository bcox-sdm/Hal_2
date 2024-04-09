using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using Device_Modbus_Sensor;

namespace Model_Oxygen_NtronSTX01
{
    public class OxygenNtronSTX01 : ModbusSensor
    {
        private OxygenNtronSTX01Settings Settings;

        public OxygenNtronSTX01(ModelNames modelName, string configFile) : base(modelName)
        {
            Settings = OxygenNtronSTX01Settings.Load(configFile);
            InitModbusSettings(Settings.SensorSettings);
        }

        protected override void InitSensor()
        {
        }

        protected override double MeasureSample()
        {
            double LastValue = 0;   // BDC todo read sample here

            CommonEvents.Processor.AddTask(new TaskEvent<DoubleArgs>(this, AppEvents.OxygenPercent, new DoubleArgs() { D = LastValue }));
            return LastValue;
        }
    }
}
