using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Essentium3D.Agito.Domain;
using Essentium3D.Domain;
using Essentium3D.Domain.Enums;

namespace Essentium3D.Agito.Domain
{
    /// <summary>
    /// Class <c>UserUnits</c> define the ratio between the axis motion and the encoder pulses
    /// 1 mm = 1000 cnts => Numerator = 1 , Denominator = 1000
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

        /// <summary>
        /// Returns the Encoder counts to User Unit Ratio. Denominator/Numerator
        /// </summary>
        public double CountsPerUnitRatio => (double)Denominator / (double)Numerator;


        /// <summary>
        /// Returns the Encoder counts to User Unit Ratio. Denominator/Numerator
        /// </summary>
        public double UnitsPerCountRatio => (double)Numerator / (double)Denominator;
    }
}
