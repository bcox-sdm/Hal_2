using System;
using Common.Events;
using System.Collections.Generic;

namespace Common.GatedEvents
{
    public class InitEventProcessor : IDescribe
    {
        #region IDescribe

        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        public string Describe(string Preface = "") { return Preface + "MainWindow"; }

        #endregion

        public InitEventProcessor(List<Type> EventContainers)
        {
            _log = log4net.LogManager.GetLogger(typeof(InitEventProcessor).Name);

            HardInit(EventContainers);

            CommonEvents.Terminate.Event += TerminateHandler;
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

        private void TerminateHandler(IDescribe Sender, GatedEventBase ThisEvent, BaseArgs Args)
        {                                                           // Terminate can be sent below and over the bridge from the gui
            if (Sender != this)
                Shutdown();
        }

        /// <summary>
        /// Shut down machine
        /// 
        /// Note that control event processor is shut down in an orderly fashion to close all models gracefully.  Data event processor just needs to be disposed.
        /// 
        /// </summary>
        public void Shutdown()
        {
            if (CommonEvents.Processor != null)
            {
                CommonEvents.Processor.DoTask(new TaskEvent(this, CommonEvents.Terminate, null,
                                              new TaskEvent(this, CommonEvents.TerminateComplete)));
                                                                    // Terminate event will alert all models to wrap up.  Each should gate the TerminateComplete event until they are done.
                                                                    // TerminateComplete event will fire after all other modules are finished with the Terminate event
                                                                    //    then DoTask will return
                CommonEvents.Processor.WaitUntilDone();             // Wait for event queue to empty
            }
        }
    }
}
