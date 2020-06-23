using AAComm.Services;
using Essentium3D.Agito.Core.Keywords;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    public partial class Axis
    {
        /// <summary>
        /// DInPort is returns a decimal value that represents the status of the digital input port.
        /// </summary>
        public int DInPort { get; internal set; }

        /// <summary>
        /// Reads specific Input
        /// </summary>
        /// <param name="inputNumber"></param>
        /// <returns></returns>
        public bool GetDigitalInput(int inputNumber) => (DInPort & (1 << inputNumber - 1)) != 0;

        /// <summary>
        /// Read only array that contains the processed and original reading of the analog input port. 
        /// The first half of the array holds the readings after they were filtered and after offset, dead band and gain were applied.
        /// The second half of the array holds the original values of the input.
        /// </summary>
        public int[] AInPort { get; internal set; } = new int[4];

        /// <summary>
        /// Returns analog read from specific <paramref name="channelNumber"/>
        /// </summary>
        /// <param name="channelNumber"> 1-8 </param>
        /// <returns></returns>
        public int GetAnalogInput(int channelNumber) => AInPort[channelNumber - 1];

        /// <summary>
        /// Contains the value of the Digital Output Port
        /// </summary>
        public int DOutPort { get; internal set; }

        /// <summary>
        /// Sets Specific bit of the Digital Output Port
        /// </summary>
        /// <param name="outputNumber"> 1 - 4 </param>
        /// <param name="outputState"> output state</param>
        /// <returns></returns>
        public void SetDigitalOutput(int outputNumber, bool outputState)
        {
            // Clear bit first
            int newDOutPort = DOutPort & ~(1 << outputNumber-1);
            newDOutPort |= outputState ? 1 << (outputNumber - 1) : newDOutPort;

            if(Messenger.SetParameter("DOutPort", newDOutPort, this.PortIdChar))
                DOutPort = newDOutPort;
        }

        // AOutPort not implemented in AMP01 or AMP02

        /// <summary>
        /// Contains the value of the Hall State
        /// </summary>
        public int HallState { get; internal set; }

    }
}
