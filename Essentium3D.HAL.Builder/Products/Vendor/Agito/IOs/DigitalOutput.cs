using Essentium3D.Agito.Core;
using Essentium3D.Agito.Domain;
using Essentium3D.HAL.Builder.Interfaces;
using Essentium3D.Support.Interfaces;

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
    public class DigitalOutput : IDigitalOutput
    {
        internal Axis Axis;
        internal int OutputNum;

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
