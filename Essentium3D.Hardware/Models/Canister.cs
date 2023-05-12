using Common.GatedEvents;
using CommonApp;
    
namespace Essentium3D.Hardware.Models
{
    public class Canister : IoBoardCanisterBase
    {
        public Canister(int id, GatedEventWithArgs<DigitalStateArgs> eventToSend) : base(id + 1, eventToSend)
        { }
    }
}