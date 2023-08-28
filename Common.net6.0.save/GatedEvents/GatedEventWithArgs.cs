using Common.Events;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace Common.GatedEvents
{
    public class GatedEventWithArgs<TArgs> : GatedEventBase
    {
        public GatedEventWithArgs(string Name, bool ProcessOnUIThread) : base(Name, ProcessOnUIThread)
        {
        }

        public GatedEventWithArgs(string Name) : base(Name, false)
        {
        }

        public event GatedEventHandler<TArgs> Event;
        private event GatedEventHandler<TArgs> Gate;

        public void RegisterEventGate(IDescribe obj, GatedEventHandler<TArgs> Handler)
        {
            RegisterEventGateObject(obj);
            Gate += Handler;
        }

        public override bool OnEvent(IDescribe obj, IDescribe Args, bool LogThis, bool AlwaysProcess)
        {
            CancellingEvent = false;
            if (Gate != null)                                       // Only process gates if someone signed up to gate this event
            {
                CloseGates();
                if (LogThis)
                    CommonEvents.DebugLog(obj, "Gate request: " + Describe() + ((Args != null) ? ", Args: " + Args.Describe() : "") + ", Gate List: " + GateList);
                Gate(obj, this, (TArgs)Args);

                //bdcbool HadToWait = false;
                while (!(GateOpen || TerminateFlag || CancellingEvent))
                {
                    //bdcHadToWait = true;
                    //bdcCommonEvents.Processor.AddTask(new TaskEvent(obj, CommonEvents.GateUpdate, new EventUpdateArgs(obj.Describe(), "Gates: " + GateList, "Event: " + Describe())) { LogThis = false });
                    WaitingForGate.WaitOne();                       // Suspend calling thread until gate is cleared or terminate is called and gate is released
                }
                //bdcif (HadToWait)                                      // Clear out gate list once done if it was displayed
                    //bdcCommonEvents.Processor.AddTask(new TaskEvent(obj, CommonEvents.GateUpdate, new EventUpdateArgs(obj.Describe(), "", "Event: " + Describe())) { LogThis = false });
            }

            if (TerminateFlag || CancellingEvent)
            {
                //bdcSystem.Diagnostics.Debug.WriteLine($"OnEvent, Event: {Name}, CancellingEvent: {CancellingEvent}");
                if (!AlwaysProcess)
                    return true;
            }

            if (Event == null)                                      // No need to do anything if no subscribers
            {
                if (LogThis)
                    CommonEvents.DebugLog(obj, "No subscribers for Task: " + Describe());
            }
            else
            {
                if (LogThis)
                    CommonEvents.DebugLog(obj, "Processing Task, obj: " + obj.Describe() + ", Event: " + Describe() + ((Args != null) ? ", Args: " + Args.Describe() : ""));

                if (ProcessOnUIThread)
                {
                    CommonEvents.uiFactory.StartNew(() => Event(obj, this, (TArgs)Args));
                    // Make this happen on the UI thread now that the gate checking and waiting is over
                }
                else
                {
                    //bdcSystem.Diagnostics.Debug.WriteLine($"OnEvent, Processing Event: {Name}, CancellingEvent: {CancellingEvent}");
                    if (Name == "PrinterState") {

                        System.Diagnostics.Debug.WriteLine($"New Status : { JsonSerializer.Serialize((TArgs)Args) }");
                    }
                    var delegates = Event.GetInvocationList();
                    var results= Parallel.ForEach(delegates, d => {
                            d.DynamicInvoke(obj, this, (TArgs)Args);
                    });
                }
            }

            return false;
        }

    }
}
