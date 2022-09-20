using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Utilities;
using Essentium3D.DeD.Settings;
using Essentium3D.Hse.Models;
using Essentium3D.Hse.Settings;
using Essentium3D.Hse.Enumerations;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MathNet.Numerics.LinearAlgebra.Double;
using Essentium3D.ModelLibrary.Printer.Client;
using Essentium3D.ModelLibrary;
using System.Numerics;
using Essentium3D.Algorithms.BedLeveling;
using Newtonsoft.Json;
using System.Threading;
using System.IO;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;
using Essentium3D.DeD.Data;
using Essentium3D.Hardware;
using Essentium3D.Hardware.Enums;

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
            _errorCallback(new HseEventArgs(Events.TOUCHSENSOR_COMMS_ERR, location, message));
        }
    }
}
