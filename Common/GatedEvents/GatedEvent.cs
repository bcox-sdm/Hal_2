using Common.Events;

namespace Common.GatedEvents
{
    public class GatedEvent : GatedEventWithArgs<BaseArgs>
    {
        public GatedEvent(string Name, bool ProcessOnUIThread) : base(Name, ProcessOnUIThread) { }
        public GatedEvent(string Name) : base(Name, false) {}
    }
}
