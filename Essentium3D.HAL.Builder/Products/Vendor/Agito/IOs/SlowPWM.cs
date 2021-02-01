using Essentium3D.Agito.Domain;
using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Products.Vendor.Agito.Domain.Interfaces;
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
    public class SlowPWM : IPulseWidthModulation , IPWM_Convertable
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
            get => _messenger.GetRegister<bool>(_regEnable.ToString());
            set => _messenger.SetRegister<bool>(_regEnable.ToString(),value);
        }

        public int DutyCycle 
        {
            get => _messenger.GetRegister<int>(_regDuty.ToString());
            set => _messenger.SetRegister<int>(_regDuty.ToString(), value);
        }

        public Register getRegDutyCycle() => _regDuty;

        public Register getRegEnable() => _regEnable;
    }
}
