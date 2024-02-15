using CommonNet6.Interfaces;

namespace Essentium3D.Hse.Models
{
    public class RequestSetParameters : RequestSetParametersBase
    {
        public IStatusItem<bool> RequestMonitor { get; set; } 
        public IStatusItem<double> SetpointMonitor { get; set; }
    }

}
