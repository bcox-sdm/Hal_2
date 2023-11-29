using System.Diagnostics;

namespace Common.GatedEvents
{
    /// <summary>
    /// Base class for generic type in lists
    /// </summary>
    abstract public class TaskEventBase : IDescribe
    {
        public IDescribe Sender;
        public bool Cancelled = false;
        public bool LogThis = true;
        public bool AlwaysProcess;
        public Stopwatch Stopwatch;
        public TaskEventBase TaskToRunWhenDone;

        public TaskEventBase AddAsLastTask(TaskEventBase Task)
        {
            TaskEventBase LastTask = this;
            while (LastTask.TaskToRunWhenDone != null)
            {
                LastTask = LastTask.TaskToRunWhenDone;
            }
            LastTask.TaskToRunWhenDone = Task;

            return this;
        }
        public abstract bool CanProcess();

        public abstract bool Process();

        public abstract void EndProcessing();

        public abstract string Describe(string Preface = "");
    }
}

