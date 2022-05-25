using Essentium3D.Agito.Core;
using Essentium3D.HAL.Builder.Interfaces;

namespace Essentium3D.HAL.Builder.Models
{
    public class AnalogInput : IAnalogInput
    {
        private Axis _axis;
        private int _inputNum;
        public double Gain { get => _axis.GetAnalogGain(_inputNum); set => _axis.SetAnalogGain(value, _inputNum); }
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
