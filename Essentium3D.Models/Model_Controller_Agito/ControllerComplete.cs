using Common;
using Common.Events;
using Common.GatedEvents;
using Essentium3D.Agito.Core;
using Model_Controller_Agito.Settings;

namespace Model_Controller_Agito
{
    public class ControllerComplete : Controller, IController, IDescribe
    {
        public string Name { get; set; }
        public ControllerSettings Settings;
        public List<Monitor> Monitors = new List<Monitor>();

        public ControllerComplete(ControllerSettings controllerSettings, Messenger messenger) : base(messenger)
        {
            Name = controllerSettings.Name;
            Settings = controllerSettings;
            InitialConfiguration = controllerSettings.controllerSettings;
            Messenger.MessageErrorEvent -= Messenger101_MessageErrorEvent;
            Messenger.MessageErrorEvent += Messenger101_MessageErrorEvent;

            foreach (var ThisMonitorSettings in controllerSettings.MonitorsSettings)
            {
                Monitors.Add(new Monitor(Messenger, ThisMonitorSettings));
            }

            GatedEventBase.Subscribe(CommonEvents.MonitorItem, MonitorItemHandler);
        }

        public static ControllerComplete Create(ControllerSettings controllerSettings)
        {
            var ThisMessenger = new Messenger(controllerSettings.messengerSettings);

            return new ControllerComplete(controllerSettings, ThisMessenger);
        }

        private void MonitorItemHandler(IDescribe Sender, GatedEventBase ThisEvent, MonitorItemArgs Args)
        {
            if (Name == Args.Item.ControllerName)
            {
                Logger.WriteDebug($"Adding item {Args.Item.Message} to monitor {Args.Item.Name}");
                var ThisMonitor = Monitors.Find(x => x.Name == Args.Item.Name);
                if (ThisMonitor == null)
                {
                    CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.HseEvent,
                                                                               new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.MonitorNameNotFound,
                                                                               ModelNames.Controller0, $"{Args.Item.Name} monitor specified by item {Args.Item.Message} not found")));
                }
                else                                                    // Add New Monitor Item to list
                {
                    ThisMonitor.Add(Args.Item);
                }
            }
        }

        public void StartMonitors()
        {
            foreach(var ThisMonitor in Monitors)
            {
                ThisMonitor.Start();
            }
        }

        public void StopMonitors()
        {
            foreach(var ThisMonitor in Monitors)
            {
                ThisMonitor.Stop();
            }
        }

        public void Messenger101_MessageErrorEvent(object? sender, string error)
        {
            Logger.WriteError($"MessageErrorEvent_101: {error}");
            Logger.WriteError("-----------------------------");
        }

        public string Describe(string Preface = "")
        {
            return Preface + Name;
        }
    }
}
