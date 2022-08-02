using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Classed used to encapsulate the functionality of PWM
    /// </summary>
    public class AgitoSlowPwm : IPulseWidthModulation
    {
        private Messenger _messenger;
        private Register _regEnable;
        private Register _regDuty;

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="outputNum"></param>
        public AgitoSlowPwm(Messenger messenger, Register regEnable, Register regDuty)
        {
            _messenger = messenger;
            _regEnable = regEnable;
            _regDuty = regDuty;
        }

        public bool Enable
        {
            get => _messenger.GetRegister<bool>(_regEnable.ToString());
            set => _messenger.SetRegister(_regEnable.ToString(), value);
        }

        public double DutyCycle
        {
            get => _messenger.GetRegister<int>(_regDuty.ToString());
            set => _messenger.SetRegister(_regDuty.ToString(), value);
        }

        public Register getRegDutyCycle() => _regDuty;

        public Register getRegEnable() => _regEnable;
    }
}
