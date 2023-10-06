using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Common.Events;

namespace Common.GatedEvents
{
    public class TaskEvent : IDescribe
    {
        public IDescribe Sender;
        public GatedEventBase Event;
        public IDescribe Args;
        public TaskEvent TaskToRunWhenDone;
        public bool AlwaysProcess;
        public bool LogThis = true;
        public Stopwatch Stopwatch;

        public log4net.ILog log { get { return CommonEvents.log; } }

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
        public TaskEvent(IDescribe Sender, GatedEventBase Event, IDescribe Args = null, TaskEvent TaskToRunWhenDone = null, bool AlwaysProcess = false)
        {
            this.Sender = Sender;
            this.Event = Event;
            this.Args = Args;
            this.TaskToRunWhenDone = TaskToRunWhenDone;
            this.AlwaysProcess = AlwaysProcess;
        }

        public static TaskEvent Make<TArgs>(IDescribe sender, gEventID key, TArgs args, TaskEvent taskToRunWhenDone = null, bool alwaysProcess = false) where TArgs : IDescribe
        {
            var ThisEvent = GatedEventBase.LookUpEvent<TArgs>(key);
            return new TaskEvent()
            {
                Sender = sender,
                Event = ThisEvent,
                Args = args,
                TaskToRunWhenDone = taskToRunWhenDone,
                AlwaysProcess = alwaysProcess
            };
        }

        /// <summary>
        /// Process this event, return next task to run if there is another one linked to this one
        /// </summary>
        /// <returns>true if event cancelled, false if processed successfully</returns>
        public bool Process()
        {
            try
            {
                return Event.OnEvent(Sender, Args, LogThis, AlwaysProcess);
            }
            catch (Exception e)
            {
                log.Error("Exception processing event: " + Describe() + ", " + e);
                throw new Exception("Exception processing event: " + Describe() + "; " + e.Message); // Capture both event and message
            }
        }

        public bool CanProcess()
        {
            return Event.CanProcess();
        }

        public void EndProcessing()
        {
            Event.EndProcessing();
        }

        public TaskEvent AddAsLastTask(TaskEvent Task)
        {
            var LastTask = this;
            while (LastTask.TaskToRunWhenDone != null)
            {
                LastTask = LastTask.TaskToRunWhenDone;
            }
            LastTask.TaskToRunWhenDone = Task;

            return this;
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
