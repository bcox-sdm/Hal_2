using Essentium3D.Hardware.Enums;

namespace Essentium3D.Hardware
{
    public abstract class BlTouchDeviceBase : BlTouchSerialDeviceBase
    {
        public BlTouchDeviceBase(string port) : base(port)
        {

        }

        public BlTouchDeviceBase()
        {

        }

        public FirmwareEnums.Responses DeployTouch()
        {
            return SendCommand(FirmwareEnums.Commands.TOUCH);
        }

        public FirmwareEnums.Responses StowPin()
        {
            return SendCommand(FirmwareEnums.Commands.STOW_PIN);
        }

        public FirmwareEnums.Responses AlarmRelease()
        {
            return SendCommand(FirmwareEnums.Commands.ALARM_RELEASE);
        }

        public FirmwareEnums.Responses AlarmReleaseStowPin()
        {
            return SendCommand(FirmwareEnums.Commands.ALARM_RELEASE_STOW_PIN);
        }

        public FirmwareEnums.Responses Configure5VLogic()
        {
            return SendCommand(FirmwareEnums.Commands.CONFIGURE_5V_LOGIC);
        }

        public FirmwareEnums.Responses ConfigureFreeLogic()
        {
            return SendCommand(FirmwareEnums.Commands.CONFIGURE_FREE_LOGIC);
        }
    }
}
