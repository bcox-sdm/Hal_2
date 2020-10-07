using Essentium3D.Agito.Core;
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
    public class DigitalOutput : IDigitalOutput
    {
        private Axis _axis;
        private int _outputNum;

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="outputNum"></param>
        public DigitalOutput(Axis axis, int outputNum)
        {
            _axis = axis;
            _outputNum = outputNum;
        }

        /// <summary>
        /// Set digital output to <paramref name="state"/>
        /// </summary>
        /// <param name="state"></param>
        public void Set(bool state)
        {
            _axis.SetDigitalOutput(_outputNum, state);
        }

        public void Toggle()
        {
            _axis.ToggleDigitalOutput(_outputNum);
        }
    }
}
