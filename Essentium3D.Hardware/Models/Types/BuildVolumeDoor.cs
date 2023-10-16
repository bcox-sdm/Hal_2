using Common.Events;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class BuildVolumeDoor : IoBoardDoorBase
    {
        public BuildVolumeDoor() : base(CommonEvents.BuildVolumeDoorOpen)
        {
        }
    }
}