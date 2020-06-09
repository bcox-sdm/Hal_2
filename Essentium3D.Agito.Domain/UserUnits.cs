using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;

namespace Essentium3D.Agito.Core
{
    /// <summary>
    /// Class <c>UserUnits</c> define the ratio between the axis motion and the encoder pulses
    /// </summary>
    public class UserUnits
    {
        /// <summary>
        /// Determines the ratio between Axis Units and encoder counts. Example: 1 mm = 1000 cnts => Numerator = 1
        /// </summary>
        public int Numerator { get; set; }

        /// <summary>
        /// Determines the ratio between Axis Units and encoder counts. Example: 1 mm = 1000 cnts => Denominator = 1000
        /// </summary>
        public int Denominator { get; set; }
    }
}
