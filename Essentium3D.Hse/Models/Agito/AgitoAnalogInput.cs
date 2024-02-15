using Essentium3D.Agito.Core;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Hse.Models
{
    public class AgitoAnalogInput : IAnalogInput
    {
        public Axis Axis;
        public int Channel;
        public double Gain { get => Axis.GetAnalogGain(Channel); set => Axis.SetAnalogGain(value, Channel); }
        public int Offset { get => Axis.GetAnalogOffset(Channel); set => Axis.SetAnalogOffset(value, Channel); }

        public AgitoAnalogInput(Axis axis, int inputNum)
        {
            Axis = axis;
            Channel = inputNum;
        }

        public double Get()
        {
            return Axis.GetAnalogInput(Channel);
        }
    }
}
