using Common.Events;
using Common.GatedEvents;

namespace CommonApp.Events
{
    public partial class SafetyStatusEvent : GatedEventWithArgs<SafetyStatusArgs>
    {
        public SafetyStatusEvent(string Name) : base(Name) 
        { }

        public override void QueueUp(IDescribe Sender, BaseArgs Args)
        {
            IntArgs args = Args as IntArgs;
            if (args != null)
            {
                Args = new SafetyStatusArgs((eSafetyStatus)args.I);
            }
            CommonEvents.Processor.AddTask(new TaskEvent(Sender, this, Args));
        }
    }
}
