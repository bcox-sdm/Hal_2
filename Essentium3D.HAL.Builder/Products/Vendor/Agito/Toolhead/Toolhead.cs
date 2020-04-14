using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.CNCAxes;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class ToolHead
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Axis> Axes { get; }
        public Heater Heater { get; }
        public Extruder Extruder { get; }
        public Axis X { get; }
        public Axis Y { get; }
        public Axis Z { get; }

    
        public string RegisterSuffix { get; set; }

        public ToolHead(List<Axis> mainAxes, Extruder extruder, Heater heater )
        {
            X = mainAxes.First(axis => axis.CNCName == "X");
            Y = mainAxes.First(axis => axis.CNCName == "Y");
            Z = mainAxes.First(axis => axis.CNCName == "Z1");
            Extruder = extruder;
            Heater = heater;
            Axes = new List<Axis>(){X,Y,Z,Extruder,Heater};
        }

        

        public ToolHead(string name, List<Axis> mainAxes, Extruder extruder, Heater heater) : this(mainAxes, extruder, heater)
        {
            Name = name;
           
        }

        public ToolHead(string name, string registerSuffix, List<Axis> mainAxes, Extruder extruder, Heater heater) : this(name, mainAxes, extruder, heater)
        {
            RegisterSuffix = registerSuffix;
        }

        public Axis GetAxisByCNCName(string cncName)
        {
            return Axes.FirstOrDefault(a => a.CNCName == cncName);
        }
    }
}
