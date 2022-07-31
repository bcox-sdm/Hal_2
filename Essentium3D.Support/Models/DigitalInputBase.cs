
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class DigitalInputBase : DigitalHardwareBase, IDigitalInput
    {
        public DigitalState State => GetState();

        public abstract DigitalState GetState();
    }
}