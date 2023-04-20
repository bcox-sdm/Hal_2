using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public enum eO2SensorResult{ Success, TestFailed, TestValueNotStabilized, ValueNotStabilized, TestValueOutOfBounds, ValueOutOfBounds }

    public class O2SensorResultArgs : BaseArgs, IDescribe
    {
        public string SensorName;
        public eO2SensorResult O2SensorResult; 

        public O2SensorResultArgs(string SensorName, eO2SensorResult O2SensorResult)
        {
            this.SensorName = SensorName;
            this.O2SensorResult = O2SensorResult;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "O2Sensor: " + SensorName + ", Result: " + O2SensorResult;
        }
    }
}
