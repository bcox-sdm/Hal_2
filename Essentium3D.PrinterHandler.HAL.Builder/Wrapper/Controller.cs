using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.HAL.Builder.Enum;
using Essentium3D.HAL.Builder.Wrapper;
namespace Essentium3D.HAL.Builder.Wrapper
{   
    public class Controller
    {
        ControllerType ControllerType { get; set; }
        List<Axis> Axes { get; set; }

        string IpAddress { get; set; }

        public Controller(string propertiesConfigurationFile, List<Axis> axesList)
        {
            //ControllerType = controllerType;
            //IpAddress = ipAddress;
            //messenger instantiation goes here
            //Axes = axes;
            //inject messenger on axes
        }
    }
}
