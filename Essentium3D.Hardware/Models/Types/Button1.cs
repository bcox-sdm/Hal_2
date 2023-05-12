using CommonApp.Events;
using Essentium3D.IOBoard.IOBoardLib.Enums;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button1 : ButtonDevice
    {
        public Button1() : base(0, AppEvents.Button1Pressed)
        { }
    }
}