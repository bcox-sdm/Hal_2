using Essentium3D.IOBoard.IOBoardLib;
using Essentium3D.IOBoard.IOBoardLib.Enums;
using Essentium3D.Hse240.Data;
using Essentium3D.Support.Models;

namespace Essentium3D.Hse240.Models
{
    public abstract class IoBoardHeaterBase : Heater
    {
        #region Members

        private IOBoardDevice _device;
        private HeaterChannel _channel;
        private bool _enableIr2Follow;

        #endregion Members

        #region Properties

        public bool IsIr2FollowEnabled => _enableIr2Follow;

        private IOBoardDevice Device => GetDevice();

        #endregion Properties

        #region Constructor

        public IoBoardHeaterBase(HeaterChannel channel, bool enableIr2Follow = false)
        {
            _enableIr2Follow = enableIr2Follow;
            _channel = channel;
        }

        #endregion Constructor

        #region Methods

        protected override bool GetEnabled()
        {
            return Device.GetHeaterEnabled(_channel);
        }

        protected override double GetSetpoint()
        {
            return Device.GetHeaterSetpoint(_channel);
        }

        protected override double GetTemperature()
        {
            return Device.GetHeaterTemperature(_channel);
        }

        protected override void SetEnabled(bool enabled)
        {
            Device.SetHeaterEnabled(_channel, enabled, !_enableIr2Follow);
        }

        protected override void SetSetpoint(double targetTemperature)
        {
            Device.SetHeaterSetpoint(_channel, (ushort)targetTemperature);
        }

        public void EnableIr2Follow()
        {
            _enableIr2Follow = true;
        }

        public void DisableIr2Follow()
        {
            _enableIr2Follow = false;
        }

        private IOBoardDevice GetDevice()
        {
            if (_device == null)
            {
                _device = DataManager.Instance.IoBoardDevice;
            }

            return _device;
        }

        #endregion Methods
    }
}