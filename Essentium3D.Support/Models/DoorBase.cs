using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;

namespace Essentium3D.Support.Models
{
    public abstract class DoorBase : IDoor
    {
        public DoorState State { get => GetDoorState(); set => SetDoorState(value); }
        public bool LogicalState => ToLogicalState(State);

        protected abstract DoorState GetDoorState();

        protected abstract void SetDoorState(DoorState state);

        public static DoorState FromLogicalState(bool state)
        {
            return state ? DoorState.Open : DoorState.Closed;
        }

        public static bool ToLogicalState(DoorState state)
        {
            switch (state)
            {
                case DoorState.Open:
                    return true;
                case DoorState.Closed:
                    return false;
                default:
                    throw new System.Exception($"Encountered unhandled door state: {state}.");
            }
        }
    }
}


