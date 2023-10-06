using Common.Events;
using Common.GatedEvents;

using System.Collections.Generic;

namespace Essentium3D.Hardware.Models
{
    [HardwareInstance]
    public sealed class Button1 : ButtonDevice
    {
        public Button1() : base(0, GatedEventBase.LookUpEvent<DigitalStateArgs>(gEventID.Button1Pressed))
        { }
    }
}