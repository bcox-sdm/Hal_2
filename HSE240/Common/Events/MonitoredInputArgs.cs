using Common.GatedEvents;

namespace Common.Events
{
    public class MonitoredInputArgs : BaseArgs, IDescribe
    {
        public MonitoredInput Param;                // Parameter for which the alarm status has changed
        public eAlarmLevel AlarmLevel;              // New Alarm level

        public MonitoredInputArgs(MonitoredInput Param, eAlarmLevel AlarmLevel)
        {
            this.Param = Param;
            this.AlarmLevel = AlarmLevel;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "MonitoredInputArgs: Param=" + Param.InputEvent.Name + ", NewAlarm=" + AlarmLevel;
        }
    }
}
