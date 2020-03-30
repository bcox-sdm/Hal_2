using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Linq.Expressions;
using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain.Configuration;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito
{
    public class ToolHead
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Axis> Axes { get; }
        public CNCAxis Heater { get; }
        public CNCAxis Extruder { get; }
        public string RegisterSuffix { get; set; }

        public ToolHead(List<Axis> axes, CNCAxis extruder, CNCAxis heater )
        {
            Axes = axes;
            Extruder = extruder;
            Heater = heater;
        }

        

        public ToolHead(string name, List<Axis> axes, CNCAxis extruder, CNCAxis heater)
        {
            Name = name;
            Axes = axes;
            Extruder = extruder;
            Heater = heater;
        }

        public ToolHead(string name, string registerSuffix, List<Axis> axes, CNCAxis extruder, CNCAxis heater)
        {
            Name = name;
            RegisterSuffix = registerSuffix;
            Axes = axes;
            Extruder = extruder;
            Heater = heater;
        }

        public Axis GetAxisByCNCName(string cncName)
        {
            return Axes.FirstOrDefault(a => a.CNCName == cncName);
        }
    }
}
