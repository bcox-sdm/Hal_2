using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class DoorBase : IDoor
    {
        public DoorState State { get => GetDoorState(); set => SetDoorState(value); }

        protected abstract DoorState GetDoorState();

        protected abstract void SetDoorState(DoorState state);
    }
}


