using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    public interface IToolHeadHSE
    {
        HSE_ToolHeadID ID { get; }
        Heater Heater { get; }
        Extruder Extruder { get; }
        MainAxis X { get; }
        MainAxis Y { get; }
        MainAxis Z { get; }
        SlowPWM PartFan { get; }
        double Speed { get; }
        double TriggerDistance { get; set; }
        double ParkEDistance { get; set; }
        double ParkXPosition { get; set; }
        double ParkYPosition { get; set; }
        double ParkZDistance { get; set; }
        Axis GetAxisByKey(char cncKey);
        IDigitalInput TouchSensor { get; }
        IDigitalInput HozzleSafetyStatus { get; }
        IDigitalOutput HozzleSafetyRelay { get; set; }


        

        
    }
}
