using CommonApp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Hse240.Services.EventProcessors
{
    public interface IEventProcessor
    {
        Task ProcessEvent(HseEventArgs args);
    }
}
