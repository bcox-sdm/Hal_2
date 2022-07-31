
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class DigitalOutputBase : DigitalHardwareBase, IDigitalOutput
    {
        public void SetState(bool state)
        {
            var digitalState = FromLogicalState(state);

            SetState(digitalState);
        }

        public abstract void SetState(DigitalState state);
    }
}