using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Hardware.Data;
using Essentium3D.Support.Models;
using System;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardDoorBase : DoorBase
    {
        private IoBoardV1 _device;

        public IoBoardDoorBase()
        {
            _device = IoBoardV1.Instance;
        }

        protected sealed override void SetDoorState(Support.Enumerations.DoorState state)
        {
            switch (state)
            {
                case Support.Enumerations.DoorState.Open:
                    {
                        _device.SetDoorPinState(DoorState.HIGH);

                        break;
                    }
                case Support.Enumerations.DoorState.Closed:
                    {
                        _device.SetDoorPinState(DoorState.LOW);

                        break;
                    }
                default:
                    {
                        throw new ArgumentException($"Encountered invalid state {state}");
                    }
            }
        }

        protected override Support.Enumerations.DoorState GetDoorState()
        {
            var state = _device.GetDoorPinState();

            switch (state)
            {
                case DoorState.LOW: return Support.Enumerations.DoorState.Closed;
                case DoorState.HIGH: return Support.Enumerations.DoorState.Open;
                default: return Support.Enumerations.DoorState.Unknown;
            }
        }
    }
}