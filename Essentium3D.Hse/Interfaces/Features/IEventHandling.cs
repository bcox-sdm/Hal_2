using Common.Events;
using CommonNet6.Settings;

// JJF -- Example separate interfaces into sub-catagories. Some of which can be more product specific if needed. 
namespace Essentium3D.Hse.Interfaces
{
    public interface IEventHandling
    {
        string Location { get; set; }
        string EventMessage { get; set; }
        EventSettingsCommon EventSettings { get; set; }
        static HseEvents DisableEvents { get; set; }
        void RaiseHseEvent(HseEventArgs args);
        void ResetLatchedErrors();
    }
}
