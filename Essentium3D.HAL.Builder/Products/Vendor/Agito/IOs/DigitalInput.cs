using Essentium3D.Agito.Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.Agito.Core
{
    /// <summary>
    /// Classed used to encapsulate the functionality of a digital output
    /// </summary>
    public class DigitalInput
    {
        private Axis _axis;
        private int _inputNum;

        /// <summary>
        /// Ctor for Digital Output requires an Axis and an output number
        /// </summary>
        /// <param name="axis"></param>
        /// <param name="inputNum"></param>
        public DigitalInput(Axis axis, int inputNum)
        {
            _axis = axis;
            _inputNum = inputNum;
        }

        /// <summary>
        /// Set digital output to <paramref name="state"/>
        /// </summary>
        /// <param name="state"></param>
        public bool Get(bool state)
        {
            return _axis.GetDigitalInput(_inputNum);
        }
    }
}
