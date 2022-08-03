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
        public Axis Axis { get; }
        public int InputNum { get; }

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="inputNum"></param>
        public AgitoDigitalInput(Axis axis, int inputNum)
        {
            Axis = axis;
            InputNum = inputNum;
        }

        /// <summary>
        /// Set digital output to <paramref name="state"/>
        /// </summary>
        /// <param name="state"></param>
        public DigitalState GetState()
        {
            var state = Axis.GetDigitalInput(InputNum);

            return DigitalInputBase.FromLogicalState(state);
        }
    }
}
