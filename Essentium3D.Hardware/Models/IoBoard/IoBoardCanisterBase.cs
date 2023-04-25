using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Models;
using System.Collections.Generic;
using Essentium3D.Support.Extensions;
using Essentium3D.Support.Interfaces;
using Essentium3D.Hardware.Data;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardCanisterBase : DigitalInputBase
    {
        // The ID will not be exposed since there is no relationship between the ioboard
        // pin connection and the physical canister order. i.e. pin 4 doesnt necessarily
        // mean canister 4 at the moment. 

        private int _id = int.MinValue;
        private IoBoardV1 _device;

        public IoBoardCanisterBase(int id)
        {
            _device = IoBoardV1.Instance;
            _id = id;
        }
        
        public sealed override DigitalState GetState()
        {
            var canisters = _device.GetCanisters();
            var enabled = new Dictionary<int, bool>()
            {
                [1] = canisters.HasFlag(CanisterEnum.Canister1),
                [2] = canisters.HasFlag(CanisterEnum.Canister2),
                [3] = canisters.HasFlag(CanisterEnum.Canister3),
                [4] = canisters.HasFlag(CanisterEnum.Canister4),
                [5] = canisters.HasFlag(CanisterEnum.Canister5),
                [6] = canisters.HasFlag(CanisterEnum.Canister6),
            }[_id];

            return DigitalInputOutputBase.FromLogicalState(enabled);
        }
    }
}