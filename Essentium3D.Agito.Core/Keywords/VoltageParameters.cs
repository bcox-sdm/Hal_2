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
    public class VoltageParameters
    {
        #region AllStatAxisData
        /// <summary> 
		/// The Vd is the output of the PI controller at the Id current control loop.
		/// </summary> 
        public int Vd { get; internal set; }

        /// <summary> 
		/// Va returns the value of the voltage applied to phase “A” in 0.1% percent of the full PWM.
		/// </summary> 
        public int Va { get; internal set; }

        /// <summary> 
		/// Vb returns the value of the voltage applied to phase “B” in 0.1% percent of the full PWM.
		/// </summary> 
        public int Vb { get; internal set; }

        /// <summary> 
		/// Vc returns the value of the voltage applied to phase “C” in 0.1% percent of the full PWM.
		/// </summary> 
        public int Vc { get; internal set; }

        /// <summary> 
		/// VBus returns the reading of the bus voltage in Millivolts.
		/// </summary> 
        public int VBus { get; internal set; }

        /// <summary> 
        /// VLogic returns the current reading of the logic supply voltage. The nominal supply voltage is 5V. If the actual supply voltage is above or below the designated limits (hard coded) the motor is disabled.
        /// </summary> 
        public int VLogic { get; internal set; }

        #endregion

        #region Read/Write Parameters


        #endregion
        /// <summary> 
        /// The Vq is the output of the PI controller at the Iq current control loop.
        /// </summary> 
        public int Vq => throw new NotImplementedException();

        
    }
}
