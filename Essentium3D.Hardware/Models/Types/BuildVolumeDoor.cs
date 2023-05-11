using CommonApp.Events;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class BuildVolumeDoor : IoBoardDoorBase
    {
        public BuildVolumeDoor()
        {
            EventToSend = AppEvents.BuildVolumeDoorOpen;
        }
    }
}