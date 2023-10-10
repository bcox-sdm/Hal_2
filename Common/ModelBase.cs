using System;
using Common.Events;
using Common.GatedEvents;

namespace Common
{
    abstract public class ModelBase : IDescribe, IDisposable
    {
        public string Name;

        abstract public bool Faulted { get; }                       // Should return true if this model is faulted

        public ModelBase()
        {}

        public ModelBase(string _Name)
        {
            Name = _Name;
        }

        public void Log(string message)
        {
            Logger.WriteDebug(message);
        }

        public string Describe(string Preface="")					// use to Overflow record of events processed to a log file
        {
               //string s = '.' + GetType().ToString();
               // s = s.Substring(s.LastIndexOf('.') + 1) + " " + Name;
               return Name;
        }

        protected virtual void ErrorEventHandler(ErrorEventArgs e)
        {
            e.Model = Name;
            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.Error, e));
            lock (this)
            {
                if ((e.State == MachineStates.Fault) && CommonEvents.AllowNormalFaultProcessing)
                    EnterFaultState();
            }
        }

        protected virtual void EnterIdleState()
        {
            Log("EnterIdleState()");
        }

        protected virtual void EnterFaultState()
        {
            Log("EnterFaultState()");
        }

        public void Dispose()
        {
            Dispose(true);
        }

        abstract protected void Dispose(bool Disposing);
    }
}
