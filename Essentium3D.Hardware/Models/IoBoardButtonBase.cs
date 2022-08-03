using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.Support.Enumerations;
using Essentium3D.Support.Interfaces;
using Essentium3D.Support.Models;
using Essentium3D.Peripherals.LL.SerialFan;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardButtonBase : DigitalInputBase
    {
        private int _id = int.MinValue;
        private IoBoardV1 _device;

        public IoBoardButtonBase(int id)
        {
            _device = IoBoardV1.Instance;
            _id = id;
        }

        public sealed override DigitalState GetState()
        {
            var state = _device.GetButtonState(_id);

            return DigitalInputOutputBase.FromLogicalState(state);
        }
    }
}