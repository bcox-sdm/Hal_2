using Common.Events;
using Essentium3D.Hardware;
using MeasurePart.BLTouch.Settings;

namespace MeasurePart.BLTouch
{
    public class TouchSensor : BlTouchDeviceBase
    {
        public delegate void ErrorCallbackDelegate(HseEventArgs e);

        private ErrorCallbackDelegate ErrorCallback;

        BLTouchSettings Settings;

        public TouchSensor(ErrorCallbackDelegate callback, BLTouchSettings settings) :base(settings.ComPort)
        {
            ErrorCallback = callback ?? throw new Exception("Missing callback");
            Settings = settings;
        }

        protected override void HandleError()
        {
            string message = "Error in communicating with BLTouch, check sensor.";
            ErrorCallback(new HseEventArgs(ErrorSeverity.Critical, (uint)HseEvents.TOUCHSENSOR_ERROR, ModelNames.BlTouch, message));
        }
    }
}
