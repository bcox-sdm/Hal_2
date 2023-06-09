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
    internal class NonCriticalProcessor : IEventProcessor, IDescribe
    {
        public NonCriticalProcessor() { }
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_NonCriticalProcessor";
        }

        public async Task ProcessEvent(HseEventArgs args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, AppEvents.TriagedEvent, args));
        }
    }
}
