using System;
using System.ComponentModel;
using Common.Events;
using Common.GatedEvents;

namespace CommonApp.Events
{
    public class HseEventArgsEvent : GatedEventWithArgs<HseEventArgs>
    {
        public HseEventArgsEvent(string Name) : base(Name)
        { }

        public override void QueueUp(IDescribe Sender, BaseArgs Args)
        {
            Int2String2Args args = Args as Int2String2Args;
            if (args != null)
            {
                Args = new HseEventArgs((HseEvents)args.I, args.S, args.S2);
            }
            CommonEvents.Processor.AddTask(new TaskEvent(Sender, this, Args));
        }
    }
}
