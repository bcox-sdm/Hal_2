using Common.Events;
using Common.GatedEvents;

namespace Essentium3D.Hardware.Models
{
    public class ButtonDevice : IoBoardButtonBase
    {
        public ButtonDevice(int id, GatedEventWithArgs<DigitalStateArgs> eventToSend) : base(id + 1, eventToSend)
        {

        }
    }
}
