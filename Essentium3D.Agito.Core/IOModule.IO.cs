using AAComm;
using AAComm.Services;
using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Domain.Keywords;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    public partial class IOModule
    {
        /// <summary>
        /// DInPort is returns a decimal value that represents the status of the digital input port.
        /// </summary>
        public int DInPort => Messenger.GetParameter<int>("DInPort", this.PortIdChar);


        /// <summary>
        /// Reads specific Input
        /// </summary>
        /// <param name="inputNumber"></param>
        /// <returns></returns>
        public bool GetDigitalInput(int inputNumber) => (DInPort & (1 << inputNumber - 1)) != 0;
        
        /// <summary>
        /// Returns analog read from specific <paramref name="channelNumber"/>
        /// </summary>
        /// <param name="channelNumber"> 1-8 </param>
        /// <returns></returns>
        public int GetAnalogInput(int channelNumber)
        {
            return Messenger.GetParameter<int>($"AInPort[{channelNumber}]", this.PortIdChar);
        }

        /// <summary>
        /// Sets gain value for an analog input
        /// </summary>
        /// <param name="gain"></param>
        /// <param name="channelNumber"></param>
        public void SetAnalogGain(double gain, int channelNumber)
        {
            Messenger.SetParameter<int>($"AInGain[{channelNumber}]", (int)(gain*AuxiliaryConstants.CONTROLLER_PERIOD), this.PortIdChar);
        }

        /// <summary>
        /// Sets offset value for an analog input
        /// </summary>
        /// <param name="offset"> mV </param>
        /// <param name="channelNumber"></param>
        public void SetAnalogOffset(int offset, int channelNumber)
        {
            Messenger.SetParameter<int>($"AInOffset[{channelNumber}]", offset, this.PortIdChar);
        }

        /// <summary>
        /// Sets filter value for an analog input
        /// </summary>
        /// <param name="filter">Hz</param>
        /// <param name="channelNumber"></param>
        public void SetAnalogFilter(double filter, int channelNumber)
        {
            Messenger.SetParameter<int>($"AInFilt[{channelNumber}]", (int)(filter*100), this.PortIdChar);
        }

        /// <summary>
        /// Returns gain value for an analog input
        /// </summary>
        /// <param name="channelNumber"></param>
        public double GetAnalogGain(int channelNumber)
        {
            return Messenger.GetParameter<double>($"AInGain[{channelNumber}]", this.PortIdChar)/(double)AuxiliaryConstants.CONTROLLER_PERIOD;
        }

        /// <summary>
        /// Returns offset value for an analog input
        /// </summary>
        /// <param name="channelNumber"></param>
        public int GetAnalogOffset(int channelNumber)
        {
            return Messenger.GetParameter<int>($"AInOffset[{channelNumber}]", this.PortIdChar);
        }

        /// <summary>
        /// Sets filter value for an analog input
        /// </summary>
        /// <param name="channelNumber"></param>
        public double GetAnalogFilter(int channelNumber)
        {
            return Messenger.GetParameter<double>($"AInFilt[{channelNumber}]", this.PortIdChar)/100.0;
        }

        /// <summary>
        /// Contains the value of the Digital Output Port
        /// </summary>
        public int DOutPort
        {
            get
            {
                return Messenger.GetParameter<int>("DOutPort", this.PortIdChar);
            }
            set
            {
                Messenger.SetParameter<int>("DOutPort", value, this.PortIdChar);
            }
        }


        /// <summary>
        /// Reads specific Output
        /// </summary>
        /// <param name="outputNumber"></param>
        /// <returns></returns>
        public bool GetDigitalOutput(int outputNumber) => (DOutPort & (1 << outputNumber - 1)) != 0;

        /// <summary>
        /// Sets Specific output of the Digital Output Port
        /// </summary>
        /// <param name="outputNumber"> 1 - 4 </param>
        /// <param name="outputState"> output state</param>
        /// <returns></returns>
        public void SetDigitalOutput(int outputNumber, bool outputState)
        {
            // Clear bit first
            if(outputState)
            {
                Messenger.SendCommand($"DOutPortSBit[{outputNumber}]", this.PortIdChar);
            }
            else
            {
                Messenger.SendCommand($"DOutPortCBit[{outputNumber}]", this.PortIdChar);
            }
        }

        /// <summary>
        /// Toggles specific output of the Digital Output Port
        /// </summary>
        /// <param name="outputNumber"></param>
        public void ToggleDigitalOutput(int outputNumber)
        {
            Messenger.SendCommand($"DOutPortTBit[{outputNumber}]", this.PortIdChar);
        }

        // AOutPort not implemented in AMP01 or AMP02
        /// <summary>
        /// Contains the value of the Hall State
        /// </summary>
        public int HallState => Messenger.GetParameter<int>("HallsValue", this.PortIdChar);


        /// <summary>
        /// Sets the output voltage <paramref name="value"/> in mV for the specivied analogue output number <paramref name="outputNumber"/>
        /// </summary>
        /// <param name="outputNumber"> 1 - 2  </param>
        /// <param name="value"> output state</param>
        /// <returns></returns>
        public void SetAnalogueOutput(int outputNumber, int value)
        {
            Messenger.SetParameter($"AOutPort[{outputNumber}]", value, this.PortIdChar);
        }

        /// <summary>
        /// Gets the output voltage in mV for the specivied analogue output number <paramref name="outputNumber"/>
        /// </summary>
        /// <param name="outputNumber"> 1 - 2  </param>
        /// <param name="value"> output state</param>
        /// <returns></returns>
        public int GetAnalogueOutput(int outputNumber)
        {
            return Messenger.GetParameter<int>($"AOutPort[{outputNumber}]", this.PortIdChar);
        }

        /// <summary>
        /// Sets offset compensation <paramref name="value"/> in mV  to specified analogue output <paramref name="outputNumber"/>
        /// </summary>
        /// <param name="outputNumber"> 1 - 4 </param>
        /// <param name="value"> mv -500 to 500</param>
        /// <returns></returns>
        public void SetAnalogueOutputOffset(int outputNumber, int value)
        {
            Messenger.SetParameter($"AOutOffset[{outputNumber}]", value, this.PortIdChar);
        }

        /// <summary>
        /// Gets offset compensation in mV  to specified analogue output <paramref name="outputNumber"/>
        /// </summary>
        /// <param name="outputNumber"> 1 - 4 </param>
        /// <returns></returns>
        public int GetAnalogueOutputOffset(int outputNumber)
        {
            return Messenger.GetParameter<int>($"AOutOffset[{outputNumber}]", this.PortIdChar);
        }

        /// <summary>
        /// Sets the specified analogue output <paramref name="outputNumber"/> to direct mode
        /// </summary>
        /// <param name="outputNumber"> 1 - 4 </param>
        /// <returns></returns>
        public void SetAnalogueOutputToDirectMode(int outputNumber)
        {
            Messenger.SetParameter($"AOutMode[{outputNumber}]", 0, this.PortIdChar);
        }

        /// <summary>
        /// Sets the specified analogue output <paramref name="outputNumber"/> to monitor mode, 
        /// </summary>
        /// <param name="outputNumber"> 1 - 4 </param>
        /// <param name="paramToMonitor"> Agito parameter, i.e. PosRef, Vel[2]</param>
        /// <param name="portId"> Agito Port</param>
        /// <param name="scale"> 2^scale, -31 to 31</param>
        /// <returns></returns>
        public void SetAnalogueOutputToMonitorMode(int outputNumber, string paramToMonitor, PortId portId, int scale = 0)
        {
            //Helper class to check limits
            string[] parameters = paramToMonitor.Split('[');
            MessageData infoData = Messenger.CommAPI.MessagesContainer.GetDataFromMnemonic(parameters[0]);
            int index = parameters.Length > 1 ? int.Parse(parameters[1].Split(']')[0]) : 0;

            int complexCanCode = infoData.CANCode;
            complexCanCode |= (int)portId << 10;
            complexCanCode |= index << 16;
            Messenger.SetParameter($"AOutMode[{outputNumber}]", complexCanCode, this.PortIdChar);
            Messenger.SetParameter($"AOutShifts[{outputNumber}]", scale, this.PortIdChar);
        }

        /// <summary>
        /// Gets analogue mode  to specified analogue output <paramref name="outputNumber"/>
        /// </summary>
        /// <param name="outputNumber"> 1 - 4 </param>
        /// <returns></returns>
        public int GetAnalogueOutputMode(int outputNumber)
        {
            return Messenger.GetParameter<int>($"AOutOffset[{outputNumber}]", this.PortIdChar);
        }


    }
}
