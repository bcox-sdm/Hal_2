using Common.Events;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public interface IEventProcessor
    {
        Task ProcessEvent(HseEventArgs args);
    }
}
