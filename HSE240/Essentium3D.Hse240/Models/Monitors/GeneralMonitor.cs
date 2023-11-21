using Common.Events;
using Common.GatedEvents;
using System;
using System.Collections.Generic;

namespace Essentium3D.Hse240.Models
{
    public class GeneralMonitor 
    {
        private List<Action> MonitorActions = new List<Action>();

        public GeneralMonitor(GatedEventWithArgs<MonitorActionArgs> MonitorSetupEvent) 
        {
            GatedEventBase.Subscribe(MonitorSetupEvent, MonitorActionHandler);
        }

        public void DoMonitorActions()
        {
            foreach (var action in MonitorActions)
                action();
        }

        private void MonitorActionHandler(IDescribe Sender, GatedEventBase ThisEvent, MonitorActionArgs Args)
        {
            MonitorActions.Add(Args.Action);
        }
    }
}
