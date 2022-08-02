using Essentium3D.Agito.Core;
using Essentium3D.Hse.Interfaces;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Models;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Classed used to encapsulate the functionality of a digital output
    /// </summary>
    public class AgitoDigitalOutput : IAgitoDigitalOutput
    {
        public Axis Axis { get; set; }
        public int OutputNum { get; set; }

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="outputNum"></param>
        public AgitoDigitalOutput(Axis axis, int outputNum)
        {
            OutputNum = outputNum;
            Axis = axis;
        }

        public void SetState(bool state)
        {
            SetState(DigitalHardwareBase.FromLogicalState(state));
        }

        /// <summary>
        /// Set digital output to <paramref name="state"/>
        /// </summary>
        /// <param name="state"></param>
        public void SetState(DigitalState state)
        {
            Axis.SetDigitalOutput(OutputNum, state.ToLogicalState());
        }

        public void Toggle()
        {
            Axis.ToggleDigitalOutput(OutputNum);
        }
    }
}
