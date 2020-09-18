using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.Peripherals
{
    /// <summary>
    /// Classed used to encapsulate the functionality of a digital output
    /// </summary>
    public class SlowPWM : IPulseWidthModulation
    {
        private Messenger _messenger;
        private Register _regEnable;
        private Register _regDuty;

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="outputNum"></param>
        public SlowPWM(Messenger messenger, Register regEnable, Register regDuty)
        {
            _messenger = messenger;
            _regEnable = regEnable;
            _regDuty = regDuty;
        }

        public bool Enable 
        { 
            get => throw new NotImplementedException();
            set => throw new NotImplementedException(); 
        }
        public int DutyCycle 
        { 
            get => throw new NotImplementedException(); 
            set => throw new NotImplementedException(); 
        }

    }
}
