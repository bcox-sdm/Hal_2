using System;
using System.Collections.Generic;
using System.Text;

namespace Essentium3D.Hardware.Enums
{
    public class FirmwareEnums
    {
        public enum Commands : byte
        {
            TOUCH = (byte)'T',
            DEPLOY_PIN = (byte)'D',
            ALARM_RELEASE = (byte)'R',
            STOW_PIN = (byte)'U',
            ALARM_RELEASE_STOW_PIN = (byte)'A',
            CONFIGURE_5V_LOGIC = (byte)'5',
            CONFIGURE_FREE_LOGIC = (byte)'F'
        }

        public enum Responses : byte
        {
            ACK = 0x06,
            NAK = 0x15
        }
    }
}
