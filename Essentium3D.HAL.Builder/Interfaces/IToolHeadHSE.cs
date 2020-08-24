using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Products.HSE_Components;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;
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
        Axis GetAxisByKey(char cncKey);

    }
}
