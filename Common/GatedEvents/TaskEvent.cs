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
        /// <param name="sender">Specify the sender of the event</param>
        /// <param name="event">Event to which clients have already subscribed</param>
        /// <param name="args">Arguments specific to this event</param>
        /// <param name="taskToRunWhenDone">Task to process after this task is done, guaranteed sequential</param>
        /// <param name="alwaysProcess">Always process this task, even if preceeding, linked task is cancelled</param>
        /// <param name="logThis">Log Event, defaults to true</param>
        public TaskEvent(IDescribe sender, GatedEventWithArgs<TArgs> @event, TArgs args = null, TaskEventBase taskToRunWhenDone = null, bool alwaysProcess = false, bool logThis = true)
        {
            Sender = sender;
            Event = @event;
            Args = args;
            TaskToRunWhenDone = taskToRunWhenDone;
            AlwaysProcess = alwaysProcess;
            LogThis = CommonEvents.IsDebugLogging ? logThis : false;
        }

        /// <summary>
        /// Process this event, return next task to run if there is another one linked to this one
        /// </summary>
        /// <returns>true if event cancelled, false if processed successfully</returns>
        public override bool Process()
        {
            Event.LogThis = LogThis;
            return Event.OnEvent(Sender, Args, AlwaysProcess);
        }

        public override bool CanProcess()
        {
            return Event.CanProcess();
        }

        public override void EndProcessing()
        {
            Event.EndProcessing();
        }

        public override string Describe()                 // use to dump record of events processed to a log file
        {
            if (Args == null)
            {
                return $"{Event.Describe()}, Sender: {Sender.Describe()}";
            }
            else
            {
                return $"{Event.Describe()}, Sender: {Sender.Describe()}, Args: {Args.Describe()}";
            }
        }
    }
}
