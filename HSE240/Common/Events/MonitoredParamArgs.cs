using Common.GatedEvents;

namespace Common.Events
{
    public class MonitoredParamArgs : BaseArgs, IDescribe
    {
        public MonitoredParameter Param;            // Parameter for which the alarm status has changed
        public eAlarmLevel AlarmLevel;              // New Alarm level
        public ErrorEventArgs Args;                 // New ErrorEvent notification to post

        public MonitoredParamArgs(MonitoredParameter Param, eAlarmLevel AlarmLevel, ErrorEventArgs Args)
        {
            this.Param = Param;
            this.AlarmLevel = AlarmLevel;
            this.Args = Args;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "MonitoredParamArgs: Param=" + Param.InputEvent.Name + ", NewAlarm=" + AlarmLevel;
        }
    }
}
