using Common.GatedEvents;

namespace Common.Events
{
    public class IOEventArgs : BaseArgs, IDescribe
    {
        public IOPointEventBase Event;                                // Event that reports value needed

        /// <summary>
        /// Set Analog output
        /// </summary>
        /// <param name="Event">Event that reports value needed</param>
        public IOEventArgs(IOPointEventBase Event)
        {
            this.Event = Event;
        }

        public string Describe(string Preface = "")
        {
            return Preface + "IOEventArgs: Name=" + Event.IOPointName;
        }
    }
}
