using Common.Events;

namespace Common.GatedEvents
{
    /// <summary>
    /// Information about an event, its sender and its arguments
    /// </summary>
    /// <typeparam name="TArgs"></typeparam>
    public class TaskEvent<TArgs> : TaskEventBase, IDescribe where TArgs : BaseArgs, IDescribe
    {
        public GatedEventWithArgs<TArgs> Event;
        public TArgs Args;

        public TaskEvent() { }

        /// <summary>
        /// Create a Event to be handled by the Task Handler
        /// </summary>
        /// <param name="Obj">Specify the sender of the event</param>
        /// <param name="Event">Event to which clients have already subscribed</param>
        /// <param name="Args">Arguments specific to this event</param>
        /// <param name="TaskToRunWhenDone">Task to process after this task is done, guaranteed sequential</param>
        /// <param name="AlwaysProcess">Always process this task, even if preceeding, linked task is cancelled</param>
        /// <param name="LogThis">Log Event, defaults to true</param>
        public TaskEvent(IDescribe Sender, GatedEventWithArgs<TArgs> Event, TArgs Args = null, TaskEventBase TaskToRunWhenDone = null, bool AlwaysProcess = false)
        {
            this.Sender = Sender;
            this.Event = Event;
            this.Args = Args;
            this.TaskToRunWhenDone = TaskToRunWhenDone;
            this.AlwaysProcess = AlwaysProcess;
            if (!CommonEvents.IsDebugLogging)
                LogThis = false;
        }

        /// <summary>
        /// Process this event, return next task to run if there is another one linked to this one
        /// </summary>
        /// <returns>true if event cancelled, false if processed successfully</returns>
        public override bool Process()
        {
            return Event.OnEvent(Sender, Args, LogThis, AlwaysProcess);
        }

        public override bool CanProcess()
        {
            return Event.CanProcess();
        }

        public override void EndProcessing()
        {
            Event.EndProcessing();
        }

        public override string Describe(string Preface = "")                 // use to dump record of events processed to a log file
        {
            if (Args == null)
            {
                return Preface + Event.Describe(Sender.Describe() + ": ");
            }
            else
            {
                return Preface + Args.Describe(Event.Describe(Sender.Describe()+": ") + ' ');
            }
        }
    }
}
