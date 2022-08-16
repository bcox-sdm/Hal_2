using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO.Ports;
using System.Management;
using System.Runtime.InteropServices;
using System.Threading;
using Essentium3D.BLTouch.Enums;

namespace Essentium3D.BLTouch
{
    /// <summary>
    /// This is the BLTouch device class
    /// This class is used to interact directly with the BLTouch hardware via usb virtual serial
    /// </summary>
    public partial class BLTouchDevice
    {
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
