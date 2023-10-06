using Common.Events;
using Common.GatedEvents;
    
namespace Essentium3D.Hardware.Models
{
    public class Canister : IoBoardCanisterBase
    {
        public int ID { get; } 
        public Canister(int id, GatedEventWithArgs<DigitalStateArgs> eventToSend) : base(id + 1, eventToSend)
        { ID = id; }
    }
}