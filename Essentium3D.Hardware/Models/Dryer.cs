using Common.GatedEvents;
using CommonApp;

namespace Essentium3D.Hardware.Models
{
    public class Dryer : IoBoardDryerBase
    {
        public Dryer(int id, GatedEventWithArgs<DigitalStateArgs> eventToSend) : base(id + 1, eventToSend)
        { }
    }

}