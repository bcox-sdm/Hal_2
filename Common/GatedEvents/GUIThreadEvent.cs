namespace Common.GatedEvents
{
    public class GUIThreadEvent<TArgs> : GatedEventWithArgs<TArgs> where TArgs : class, IDescribe
    {
        public GUIThreadEvent(string Name) : base(Name, true) { }
    }
}

