using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Essentium3D.HAL.Builder.Products.Vendor.Agito.IOs
{
    public class AnalogInput : IAnalogInput
    {
        private Axis _axis;
        private int _inputNum;
        public double Gain { get =>  _axis.GetAnalogGain(_inputNum); set => _axis.SetAnalogGain(value, _inputNum); }
        public int Offset { get => _axis.GetAnalogOffset(_inputNum); set => _axis.SetAnalogOffset(value, _inputNum); }

        public AnalogInput(Axis axis, int inputNum)
        {
            _axis = axis;
            _inputNum = inputNum;
        }

        public double Get()
        {
            return _axis.GetAnalogInput(_inputNum);
        }
    }
}
