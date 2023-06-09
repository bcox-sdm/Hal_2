using System;
using Common.Events;
using System.Collections.Generic;

namespace Common.GatedEvents
{
    public class InitEventProcessor : IDescribe
    {
        private string Name;
        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "") { return Preface + Name; }

        #endregion

        public InitEventProcessor(string Name, List<Type> EventContainers)
        {
            this.Name = Name;

            _log = log4net.LogManager.GetLogger(typeof(InitEventProcessor).Name);

            HardInit(EventContainers);
        }

        private void HardInit(List<Type> EventContainers)
        {
            foreach (var EventContainer in EventContainers)
            {
                CommonEvents.InitializeEvents(EventContainer);
            }

            CommonEvents.DoGuiThreadSoftInit();

            CommonEvents.Processor = new EventProcessor() { MaxNumberOfThreads = 15 };
        }

        public void DoSoftInit()
        {
            CommonEvents.Processor.StartEventProcessing(null);      // Start event processing now that all models are declared and subscribed to events that they are interested in

            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.SoftInit, null,
                                           new TaskEvent(this, CommonEvents.IOInitComplete, null,
                                           new TaskEvent(this, CommonEvents.SoftInitComplete, null))));
                                                                    // SoftInit starts the initialization process if models don't automatically initialize when constructed
                                                                    // Each model that processes input from physical devices should gate IOInitComplete until they have posted event(s) showing the initial state of their inputs
                                                                    // Models that rely on events reporting input from other models should wait for the IOInitComplete event before they continue to initialize
                                                                    // Each model should gate SoftInitComplete until they are fully initialized and ready to work or their failure to initialize is posted as event(s)
        }

        /// <summary>
        /// Shut down machine
        /// 
        /// Note that control event processor is shut down in an orderly fashion to close all models gracefully.  Data event processor just needs to be disposed.
        /// 
        /// </summary>
        public void Shutdown(bool ShutDownMachine)
        {
            System.Diagnostics.Debug.WriteLine("Shutdown");
            if (CommonEvents.Processor != null)
            {
                TaskEvent Task = new TaskEvent(this, CommonEvents.Terminate);
                if (ShutDownMachine)
                    Task.AddAsLastTask(new TaskEvent(this, CommonEvents.TerminateMachine));
                Task.AddAsLastTask(new TaskEvent(this, CommonEvents.TerminateComplete));
                CommonEvents.Processor.DoTask(Task);
                                                                    // Terminate event will alert all models to wrap up.  Each should gate the TerminateComplete event until they are done.
                                                                    // TerminateMachine event will tell machine to start shutting down
                                                                    // TerminateComplete event will fire after all other modules are finished with the Terminate event
                                                                    //    then DoTask will return
                CommonEvents.Processor.WaitUntilDone();             // Wait for event queue to empty
            }
            System.Diagnostics.Debug.WriteLine("Shutdown Done");
        }
    }
}
