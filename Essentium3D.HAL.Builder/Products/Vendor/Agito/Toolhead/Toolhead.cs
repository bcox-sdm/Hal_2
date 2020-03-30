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
    public class Toolhead
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<Axis> Axes { get; }
        public CNCAxis Heater { get; }
        public CNCAxis Extruder { get; }
        public string RegisterSuffix { get; set; }
        public Toolhead(List<Axis> axes, CNCAxis extruder, CNCAxis heater )
        {
            Axes = axes;
            Extruder = extruder;
            Heater = heater;
        }

        

        public Toolhead(string name, List<Axis> axes, CNCAxis extruder, CNCAxis heater)
        {
            Name = name;
            Axes = axes;
            Extruder = extruder;
            Heater = heater;
        }

        public Toolhead(string name, string registerSuffix, List<Axis> axes, CNCAxis extruder, CNCAxis heater)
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

        /*
         *public Axis  X, Y, Z, E;
        // Heater H;
        public Register ERatio;  // Register
        public Register HeaterTarget, HeaterTemp;
        public Register ExtruderTarget, ExtruderSpeed, ExtSyncEnable, ExtruderMotionMode;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="ports"> Exactly 4 items</param>
        /// <param name="eRatio"></param>
        /// <param name="ExtruderRegisters"> ExtruderTarget, ExtruderSpeed, ExtSyncEnable, ExtruderMotionMode </param>
        /// <param name="HeaterRegisters"></param>
        public ToolHead(List<Axis> ports, Register eRatioRegister, Register[] ExtruderRegisters, Register[] HeaterRegisters)
        {
            X = ports[0];
            Y = ports[1];
            Z = ports[2];
            E = ports[3];
            ERatio = eRatioRegister;
            ExtruderTarget = ExtruderRegisters[0];
            ExtruderSpeed = ExtruderRegisters[1];
            ExtSyncEnable = ExtruderRegisters[2];
            ExtruderMotionMode = ExtruderRegisters[3];
            HeaterTarget = HeaterRegisters[0];
            HeaterTemp = HeaterRegisters[0];
        }
         *
         *
         */

    }
}
