using Common.Events;
using Common.GatedEvents;
using CommonApp;
using CommonApp.Events;
using log4net;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class InformationProcessor : IEventProcessor, IDescribe
    {
        public InformationProcessor() { }
        public log4net.ILog log { get { return CommonEvents.log; } }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_InformationPRocessor";
        }

        public async Task ProcessEvent(HseEventArgs args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(this, CommonEvents.TriagedEvent, args));
        }
    }
}
