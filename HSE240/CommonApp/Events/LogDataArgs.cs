using Common.Events;
using Common.GatedEvents;

namespace CommonApp
{
    public class LogDataArgs : BaseArgs, IDescribe
    {
        public dynamic EventToLog;   // Event to subscribe to get data to be logged

        /// <summary>
        /// Select a data reporting event to log
        /// </summary>
        /// <param name="EventToLog"></param>
        public LogDataArgs(dynamic EventToLog)
        {
            this.EventToLog = EventToLog;
        }

        public string Describe(string Preface = "") { return Preface + " Event: " + EventToLog.Name; }
    }
}
