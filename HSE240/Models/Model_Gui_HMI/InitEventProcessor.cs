using Common;
using Common.GatedEvents;
using Common.Events;
using CommonApp;
using log4net;

namespace Model_Event_Bridge
{
    public class InitEventProcessor : IDescribe
    {
        #region Events

        private EventBridge Bridge;
        protected readonly log4net.ILog _log;
        public log4net.ILog log { get { return _log; } }

        #endregion

        public InitEventProcessor()
        {
            _log = log4net.LogManager.GetLogger(typeof(InitEventProcessor).Name);

            HardInit();
        }

        private void HardInit()
        {
            CommonEvents.InitializeEvents(typeof(CommonEvents));
            CommonEvents.InitializeEvents(typeof(AppEvents));
            CommonEvents.DoGuiThreadSoftInit();

            SettingsHandler.OpenSettings("Hse240 Settings");

            CommonEvents.Processor = new EventProcessor() { MaxNumberOfThreads = 15 };

            Bridge = new EventBridge("Hse240");
            Bridge.RestoreSettings();
        }

        public void DoSoftInit()
        {
            CommonEvents.Processor.StartEventProcessing(null);     // Start event processing now that all models are declared and subscribed to events that they are interested in

            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.SoftInit, null,
                                           new TaskEvent(this, CommonEvents.IOInitComplete, null,
                                           new TaskEvent(this, CommonEvents.SoftInitComplete, null))));
            // Each model needs to gate SoftInitComplete to ensure that Init runs to completion before models move to idle or fail state
        }

        public string Describe(string Preface = "") { return Preface + "MainWindow"; }

    }
}
