using System;
using Common.Events;
using Common.GatedEvents;

namespace Common
{
    abstract public class ModelBase : IDescribe, IDisposable
    {
        public string Name;

        public virtual bool Faulted { get { return false; } }       // Should return true if this model is faulted

        public ModelBase()
        {}

        public ModelBase(string _Name)
        {
            Name = _Name;
        }

        public string Describe(string Preface="")					// Describes this model for use in a log file
        {
               //string s = '.' + GetType().ToString();
               // s = s.Substring(s.LastIndexOf('.') + 1) + " " + Name;
               return Name;
        }

        protected virtual void ErrorEventHandler(ErrorEventArgs e)
        {
            e.Model = Name;
            CommonEvents.Processor.AddTask(new TaskEvent<ErrorEventArgs>(this, CommonEvents.Error, e));
            lock (this)
            {
                if ((e.State == MachineStates.Fault) && CommonEvents.AllowNormalFaultProcessing)
                    EnterFaultState();
            }
        }

        protected virtual void EnterIdleState()
        {
            Logger.WriteDebug("EnterIdleState()");
        }

        protected virtual void EnterFaultState()
        {
            Logger.WriteDebug("EnterFaultState()");
        }

        public void Dispose()
        {
            Dispose(true);
        }

        abstract protected void Dispose(bool Disposing);
    }
}
