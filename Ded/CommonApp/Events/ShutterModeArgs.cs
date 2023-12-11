using Common.Events;
using XirisWeldSDK;

namespace CommonApp.Events
{
    public class ShutterModeArgs : BaseArgs
    {
        public Camera.ShutterModes ShutterMode;

        public ShutterModeArgs(Camera.ShutterModes ShutterMode)
        {
            this.ShutterMode = ShutterMode;
        }

        public override string Describe(string Preface = "") { return $"{Preface}ShutterMode: {ShutterMode}"; }
    }
}
