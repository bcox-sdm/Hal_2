using Common;
using Common.Events;
using Common.GatedEvents;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public class InformationProcessor : DeviceBase, IEventProcessor, IDescribe
    {
        public InformationProcessor() { }

        public string Describe(string Preface = "")
        {
            return $"{Preface}_InformationPRocessor";
        }

        public async Task ProcessEvent(HseEventArgs args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent<HseEventArgs>(this, CommonEvents.TriagedEvent, args));
        }
    }
}
