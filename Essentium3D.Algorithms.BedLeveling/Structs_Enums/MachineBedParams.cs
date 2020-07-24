using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Algorithms.BedLeveling.Structs
{
    public class MachineBedParams
    {
        /// <summary>
        /// Global X Y position of Z1 screw
        /// </summary>
        public double[] Z1Screw { get; set; }
        /// <summary>
        /// Global X Y position of Z2 screw
        /// </summary>
        public double[] Z2Screw { get; set; }
        /// <summary>
        /// Global X Y position of Z3 screw
        /// </summary>
        public double[] Z3Screw { get; set; }
        /// <summary>
        /// Global X Y position of Home sensors
        /// </summary>
        public double[] HomeSensor { get; set; }


    }
}
