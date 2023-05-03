using Essentium3D.Support.Enumerations;

namespace Essentium3D.Support.Interfaces
{
    public interface IDoor : IHardware
    {
        DoorState DoorState { get; set; }
    }
}