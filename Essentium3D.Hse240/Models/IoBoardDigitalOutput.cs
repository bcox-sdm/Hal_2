using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Hse240.Data;
using Essentium3D.Support.Models;

namespace Essentium3D.Hse240.Models
{
    public class IoBoardDigitalOutput : DigitalOutput
    {
        private IOBoardDevice _device;

        private IOBoardDevice Device => GetDevice();

        public IoBoardDigitalOutput()
        {

        }

        public override void SetState(bool state)
        {
            Device.SetLightState(Light.GreenLight, state ? LightState.On : LightState.Off);
        }

        private IOBoardDevice GetDevice()
        {
            if (_device == null)
            {
                _device = DataManager.Instance.IoBoardDevice;
            }

            return _device;
        }
    }
}