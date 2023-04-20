using System;
using System.Diagnostics;

using Common.Events;

namespace Common.GatedEvents
{
    public class TaskEvent : IDescribe
    {
        public IDescribe Sender;
        public GatedEventBase Event;
        public IDescribe Args;
        public TaskEvent TaskToRunWhenDone;
        public bool LogThis;
        public Stopwatch Stopwatch;

        public log4net.ILog log { get { return CommonEvents.log; } }

        /// <summary>
        /// Create a Event to be handled by the Task Handler
        /// </summary>
        /// <param name="Obj">Specify the sender of the event</param>
        /// <param name="Event">Event to which clients have already subscribed</param>
        /// <param name="Args">Arguments specific to this event</param>
        /// <param name="TaskToRunWhenDone">Event to handle after this task is done, guaranteed sequential</param>
        /// <param name="LogThis">Log Event, defaults to true</param>
        public TaskEvent(IDescribe Sender, GatedEventBase Event, IDescribe Args = null, TaskEvent TaskToRunWhenDone = null, bool LogThis = true)
        {
            this.Sender = Sender;
            this.Event = Event;
            this.Args = Args;
            this.TaskToRunWhenDone = TaskToRunWhenDone;
            this.LogThis = LogThis;
        }

        /// <summary>
        /// Process this event, return next task to run if there is another one linked to this one
        /// </summary>
        /// <returns></returns>
        public void Process()
        {
            try
            {
                Event.OnEvent(Sender, Args, LogThis);
            }
            catch (Exception e)
            {
                log.Error("Exception processing event: " + Describe() + ", " + e);
                throw new Exception("Exception processing event: " + Describe() + "; " + e.Message); // Capture both event and message
            }
        }

        public bool StartProcessing()
        {
            return Event.StartProcessing();
        }

        public void EndProcessing()
        {
            Event.EndProcessing();
        }

        public string Describe(string Preface = "")                 // use to dump record of events processed to a log file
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
