using System;
using System.Collections.Generic;
using System.ComponentModel;
namespace Essentium3D.Agito.Core
{
    public class ToolHead
    { 
        public Axis  X, Y, Z, E;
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
    }


}
