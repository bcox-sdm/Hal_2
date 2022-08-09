using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Hardware.Data;
using Essentium3D.Support.Models;
using Essentium3D.Support.Enumerations;

namespace Essentium3D.Hardware.Models
{
    public abstract class IoBoardBuildVolumeLightBase : DigitalOutputBase
    {
        private IoBoardV1 _device;
        private Light _channel;

        protected IoBoardBuildVolumeLightBase(Light channel)
        {
            _device = IoBoardV1.Instance;
            _channel = channel;
        }

        public override void SetState(DigitalState state)
        {
            var outputState = state == DigitalState.High ? LightState.On : LightState.Off;

            _device.SetLightState(_channel, outputState);
        }
    }
}