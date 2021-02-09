using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Parameters
{
    /// <summary>
    /// This contains all parameters that are modified often by the common user
    /// </summary>
    public class UserParametersType
    {
        //TODO: Maybe add Toolhead Offsets
        /// <summary>
        /// Standby Temperature for H0
        /// </summary>
        public double StanbyTemp_H0 { get;  set; }

        /// <summary>
        /// Standby Temperature for H1
        /// </summary>
        public double StanbyTemp_H1 { get;  set; }
        /// <summary>
        /// Stores the default distance to move on a relative motion of X and Y
        /// </summary>
        public double XYDistance { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of Z
        /// </summary>
        public double ZDistance { get; set; }

        /// <summary>
        /// Stores the default distance to move on a relative motion of E
        /// </summary>
        public double EDistance { get; set; }
        /// <summary>
        /// Stores the default distance that is used in Z to move before motions of X and Y
        /// </summary>
        public double SafeZDistance { get; set; }

        /// <summary>
        /// Stores the default speed to move on X and Y
        /// </summary>
        public double XYSpeed { get; set; }
        /// <summary>
        /// Stores the default speed to move on Z
        /// </summary>
        public double ZSpeed { get; set; }
        /// <summary>
        /// Stores the default speed to move on E
        /// </summary>
        public double ESpeed { get; set; }
        /// <summary>
        /// Period in ms for print buffer refill loop
        /// </summary>
        public int? PrintLoopPeriod { get; set; }
    }
}
