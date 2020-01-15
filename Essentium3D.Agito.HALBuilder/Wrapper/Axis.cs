using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Enum;
namespace Essentium3D.HAL.Builder.Wrapper
{
    public class Axis
    {
        /// <summary>
        /// When connecting to the State Machine, make sure this configuration is sent to the controller
        /// </summary>
        //AxisId
        public ControllerPort Port { get; set; }
        public string PropertiesConfigurationFile { get; set; }
        public Axis(string propertiesConfigurationFile) {
            PropertiesConfigurationFile = propertiesConfigurationFile;
        }
    }
}
