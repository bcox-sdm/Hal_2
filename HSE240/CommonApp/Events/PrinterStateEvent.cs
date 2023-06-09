using Common.Events;
using Common.GatedEvents;
using Essentium3D.Internal.Domain.Enums;

namespace CommonApp.Events
{
    public partial class PrinterStateEvent : GatedEventWithArgs<PrinterStateArgs>
    {
        public PrinterStateEvent(string Name) : base(Name)
        { }

        public override void QueueUp(IDescribe Sender, BaseArgs Args)
        {
            IntArgs args = Args as IntArgs;
            if (args != null)
            {
                Args = new PrinterStateArgs((MainState)args.I);
            }
            CommonEvents.Processor.AddTask(new TaskEvent(Sender, this, Args));
        }
    }
}
