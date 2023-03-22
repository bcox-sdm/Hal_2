namespace Common.GatedEvents
{
    public class GUIThreadEvent<TArgs> : GatedEventWithArgs<TArgs>
    {
        public GUIThreadEvent(string Name) : base(Name, true) { }
    }
}

