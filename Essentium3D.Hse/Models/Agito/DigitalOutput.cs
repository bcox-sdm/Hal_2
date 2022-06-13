using Essentium3D.Agito.Core;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Models
{
    /// <summary>
    /// Classed used to encapsulate the functionality of a digital output
    /// </summary>
    public class DigitalOutput : IDigitalOutput
    {
        public Axis Axis { get; set; }
        public int OutputNum { get; set; }

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="outputNum"></param>
        public DigitalOutput(Axis axis, int outputNum)
        {
            Axis = axis;
            OutputNum = outputNum;
        }

        /// <summary>
        /// Set digital output to <paramref name="state"/>
        /// </summary>
        /// <param name="state"></param>
        public void Set(bool state)
        {
            Axis.SetDigitalOutput(OutputNum, state);
        }

        public void Toggle()
        {
            Axis.ToggleDigitalOutput(OutputNum);
        }
    }
}
