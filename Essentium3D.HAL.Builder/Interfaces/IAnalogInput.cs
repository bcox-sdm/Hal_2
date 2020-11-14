using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Interfaces
{
    interface IAnalogInput
    {
        /// <summary>
        /// Gain in: Voltage = Gain*(RawInput + Offset)
        /// </summary>
        double Gain { get; set;}
        /// <summary>
        /// Offset [mV] in: Voltage = Gain*(RawInput + Offset)
        /// </summary>
        int Offset { get; set; }
        /// <summary>
        /// Returns Voltage value.
        /// </summary>
        /// <returns></returns>
        double Get();
    }
}
