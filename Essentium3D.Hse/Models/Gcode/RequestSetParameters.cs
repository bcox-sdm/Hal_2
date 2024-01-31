using Essentium3D.Hse.Interfaces.Monitors;

namespace Essentium3D.Hse.Models
{
    public class RequestSetParameters : RequestSetParametersBase
    {
        public IStatusItem<bool> RequestMonitor { get; set; } 
        public IStatusItem<double> SetpointMonitor { get; set; }
    }

}
