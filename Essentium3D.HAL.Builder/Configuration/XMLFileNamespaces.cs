using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Configuration
{
    public static class XMLFileNamespaces
    {
        public const string CNC_EXTRUDER= "CNCExtruder";
        public const string CNC_HEATER = "CNCHeater";

        public const string REGISTERS = "Registers";
        public const string REGISTER = "Register"; // /Registers/Register

        public const string AXIS = "/Axis/{0}";
        public const string CONTROLLER = "/Controller/{0}";
        public const string MESSAGING = "/Messaging/{0}";

        public const string TOOLHEAD = "/Toolhead/{0}";
        public const string CAL_SENSOR = "/Peripherals/Sensors/Calibration/{0}";

    }
}
