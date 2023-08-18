using Essentium3D.Agito.Core;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Classed used to encapsulate the functionality of a digital output
    /// </summary>
    public class AgitoDigitalInput : IDigitalInput
    {
        public IOModule IOSource { get; }
        public int InputNum { get; }

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="IOSource"></param>
        /// <param name="inputNum"></param>
        public AgitoDigitalInput(IOModule IOSource, int inputNum)
        {
            this.IOSource = IOSource;
            InputNum = inputNum;
        }

        /// <summary>
        /// Set digital output to <paramref name="state"/>
        /// </summary>
        /// <param name="state"></param>
        public DigitalState GetState()
        {
            var state = IOSource.GetDigitalInput(InputNum);

            return DigitalInputBase.FromLogicalState(state);
        }
    }
}
