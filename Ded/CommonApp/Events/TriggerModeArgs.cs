using Common.Events;
using XirisWeldSDK;

namespace CommonApp.Events
{
    public class TriggerModeArgs : BaseArgs
    {
        public Camera.TriggerModes TriggerMode;

        public TriggerModeArgs(Camera.TriggerModes TriggerMode)
        {
            this.TriggerMode = TriggerMode;
        }

        public override string Describe() { return $"TriggerMode: {TriggerMode}"; }
    }
}
