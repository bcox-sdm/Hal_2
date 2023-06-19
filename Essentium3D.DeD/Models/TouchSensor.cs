using CommonApp;
using Essentium3D.DeD.Settings;
using Essentium3D.Hardware;
using Essentium3D.Hse.Models;
using System;

namespace Essentium3D.DeD.Models
{
    public class TouchSensor : BlTouchDeviceBase
    {
        // JJF -- FYI, okay bye haha thanks looks good
        public delegate void ErrorCallbackDelegate(HseEventArgs e);

        private ErrorCallbackDelegate _errorCallback; 
            
        public TouchSensor(ErrorCallbackDelegate callback, BLTouchSettings settings) :base(settings.ComPort)
        {
            _errorCallback = callback ?? throw new Exception("Missing callback");
        }

        private TouchSensor()
        {

        }

        protected override void HandleError()
        {
            string location = "BLTouch Communication";
            string message = "Error in communicating with BLTouch, check sensor.";
            _errorCallback(new HseEventArgs(ErrorSeverity.Critical, (uint) HseEvents.TOUCHSENSOR_ERROR, location, message));
        }
    }
}
