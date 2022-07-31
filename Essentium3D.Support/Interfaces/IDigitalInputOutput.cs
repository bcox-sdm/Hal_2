using Essentium3D.Support.Enumerations;

namespace Essentium3D.Support.Interfaces
{
    public interface IDigitalInputOutput : IDigitalOutput, IDigitalInput
    {
        DigitalState State { get; set; }
    }
}
