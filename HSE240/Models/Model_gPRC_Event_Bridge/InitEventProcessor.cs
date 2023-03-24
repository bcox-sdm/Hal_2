using System;
using Common;
using Common.GatedEvents;
using Common.Events;
using log4net;
using CommonApp;
using System.Collections.Generic;

namespace Model_gRPC_Event_Bridge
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
                                                                    // Each model needs to gate SoftInitComplete to ensure that Init runs to completion before models move to idle or fail state
        }

    }
}
