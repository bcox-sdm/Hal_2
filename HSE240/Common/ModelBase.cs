using System;
using System.Xml.Linq;
using Common.Events;
using Common.GatedEvents;

namespace Common
{
    abstract public class ModelBase : IDescribe, IDisposable, ISettingsHandler
    {
        public string Name;

        abstract public bool Faulted { get; }                       // Should return true if this model is faulted

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public ModelBase()
        {}

        public ModelBase(string _Name)
        {
            Name = _Name;
            _log = log4net.LogManager.GetLogger(Name);

            CommonEvents.SoftInit.Event += SoftInitHandler;
            CommonEvents.SoftInitComplete.Event += StateMachine;
            CommonEvents.Start.Event += StateMachine;
            CommonEvents.Pause.Event += StateMachine;
            CommonEvents.Resume.Event += StateMachine;
            CommonEvents.Terminate.Event += StateMachine;

            SettingsHandler.Register(this);
        }

        public string Describe(string Preface="")					// use to Overflow record of events processed to a log file
        {
               //string s = '.' + GetType().ToString();
               // s = s.Substring(s.LastIndexOf('.') + 1) + " " + Name;
                return Name;
        }

        protected virtual void StateMachine(Object Sender, GatedEventBase ThisEvent, EventArgs Args)
        {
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

        /// <summary>
        /// SoftInitHandler - Should reinitialize all device models with exception of subscribing to events and gates 
        ///             Plug-ins should not be reloaded unless not loaded previously, settings should remain as-is
        /// </summary>
        protected void SoftInitHandler(Object Sender, GatedEventBase ThisEvent, EventArgs Args)
        {
            log.Debug("SoftInitHandler");
            SoftInit();
        }

        public abstract void SoftInit();

        protected virtual void EnterIdleState()
        {
            log.Debug("EnterIdleState()");
        }

        protected virtual void EnterFaultState()
        {
            log.Debug("EnterFaultState()");
        }

        abstract public void SaveSettings(XElement SettingsRoot = null);

        abstract public void RestoreSettings(XElement SettingsRoot = null);

        public void Dispose()
        {
            Dispose(true);
        }

        abstract protected void Dispose(bool Disposing);
    }
}
