using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;
using Essentium3D.Hardware.Data;
using Essentium3D.Support.Models;
using System;
using System.Linq;
using Essentium3D.Support.Extensions;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardDryerBase : DigitalInputOutputBase
    {
        private IoBoardV1 _device;
        private int _id;

        public IoBoardDryerBase(int id)
        {
            _device = IoBoardV1.Instance;
            _id = id;
        }

        public sealed override void SetState(DigitalState state)
        {
            _device.SetDryerEnable(_id, state.ToLogicalState());
        }

        public sealed override DigitalState GetState()
        {
            var state = _device.GetDryerEnabled(_id);

            return FromLogicalState(state);
        }
    }
}