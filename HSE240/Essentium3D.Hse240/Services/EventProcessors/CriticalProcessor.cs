using Common.Events;
using Common.GatedEvents;
using CommonApp.Events;
using CommonApp;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class CriticalProcessor : IEventProcessor, IDescribe
    {
        public CriticalProcessor() { }

        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_CriticalProcessor";
        }

        public async Task ProcessEvent(HseEventArgs args)
        {
            





            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
        }
    }
}
