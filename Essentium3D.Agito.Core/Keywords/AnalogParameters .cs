using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core.Keywords
{
    /// <summary>
    /// Structure that contains all axis voltage parameters
    /// </summary>
    public class AnalogParameters
    {
        /// <summary> 
        /// AInPort is a read only array that contains the processed and original reading of the analog input port. The first half of the array holds the readings after they were filtered and after offset, dead band and gain were applied.
        /// </summary> 
        public int AInPort;
        /// <summary> 
        /// The value entered into AOutPort[1] will appear on Analog Out 1 if AOutMode[1] = 0. The value entered into AOutPort[2] will appear on Analog Out 2 if AOutMode[2] = 0. 
        /// The value of AOutPort is in mV.Please refer to the hardware manual for the DAC resolution and output Voltage.
        /// </summary> 
        public int AOutPort;
    }
}
