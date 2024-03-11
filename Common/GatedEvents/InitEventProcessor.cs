using Common.Events;
using System;
using System.Collections.Generic;
using System.Threading;

namespace Common.GatedEvents
{
    public class InitEventProcessor : IDescribe
    {
        private string Name;
        #region IDescribe

        public string Describe(string Preface = "") { return Preface + Name; }

        #endregion

        public InitEventProcessor(string Name, List<Type> EventContainers)
        {
            this.Name = Name;

            HardInit(EventContainers);
        }

        private void HardInit(List<Type> EventContainers)
        {
            Logger.WriteDebug("HardInit");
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

            CommonEvents.Processor.AddTask(new TaskEvent<BaseArgs>(this, CommonEvents.HardwareComplete, null,
                                           new TaskEvent<BaseArgs>(this, CommonEvents.SoftInit, null,
                                           new TaskEvent<BaseArgs>(this, CommonEvents.IOInitComplete, null,
                                           new TaskEvent<BaseArgs>(this, CommonEvents.SoftInitComplete, null)))));
                                                                    // HardwareComplete starts teh initialization process.  Models that rely on other events to set up their subscriptions and/or gates
                                                                    // should register to gate this event in their constructor to be sure that all initialization is complete prior to SoftInit processing
                                                                    // SoftInit starts the software/device initialization process.  All models should have regisgtered their subscriptions and gates before this event is processed.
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
        /// <param name="ShutDownMachine">True if to shutdown machine (called from gui), false if called from machine</param>
        public void Shutdown(bool ShutDownMachine)
        {
            Logger.WriteDebug("Shutdown");
            if (CommonEvents.Processor != null)
            {
                TaskEventBase Task = new TaskEvent<BaseArgs>(this, CommonEvents.Terminate);
                if (ShutDownMachine)
                    Task.AddAsLastTask(new TaskEvent<BaseArgs>(this, CommonEvents.TerminateMachine));
                Task.AddAsLastTask(new TaskEvent<BaseArgs>(this, CommonEvents.TerminateComplete));
                CommonEvents.Processor.DoTask(Task);                // Terminate event will alert all models to wrap up.  Each should gate the TerminateComplete event until they are done.
                                                                    // TerminateMachine event will tell machine to start shutting down
                                                                    // TerminateComplete event will fire after all other modules are finished with the Terminate event
                                                                    //    then DoTask will return
                Thread thread = new Thread(() => CommonEvents.Processor.WaitUntilDone());
                thread.Name = "TerminateWaiting";
                thread.Start();                                     // Wait for event queue to empty and processor threads to complete
                                                                    // Since this may be called from an event, use an new thread so all event processor threads can terminate
            }
        }
    }
}
