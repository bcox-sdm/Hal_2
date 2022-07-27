
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class DigitalOutput : IDigitalOutput
    {
        public abstract void SetState(bool state);
    }
}