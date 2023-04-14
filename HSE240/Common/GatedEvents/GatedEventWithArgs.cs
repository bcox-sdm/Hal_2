using Common.Events;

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

        public override bool OnEvent(IDescribe obj, IDescribe Args, bool LogThis)
        {
            if (Event == null)                                      // No need to do anything if no subscribers
            {
                if (LogThis)
                    CommonEvents.DebugLog(obj, "No subscribers for Task: " + Describe());
                return false;
            }
            else                                                    // Have subscribers
            {
                if (Gate != null)                                   // Only process gates if someone signed up to gate this event
                {
                    CloseGates();
                    if (LogThis)
                        CommonEvents.DebugLog(obj, "Gate request: " + Describe() + ((Args != null) ? ", Args: " + Args.Describe() : "") + ", Gate List: " + GateList);
                    Gate(obj, this, (TArgs) Args);

                    bool HadToWait = false;
                    while (!GateOpen)
                    {
                        HadToWait = true;
                        CommonEvents.Processor.AddTask(new TaskEvent(obj, CommonEvents.GateUpdate, new EventUpdateArgs(obj.Describe(),"Gates: "+ GateList, "Event: "+Describe()), null, false));
                        WaitingForGate.WaitOne();                   // Suspend calling thread until gate is cleared or terminate is called and gate is released
                        if (TerminateFlag || CancellingEvent)
                        {
                            CommonEvents.Processor.AddTask(new TaskEvent(obj, CommonEvents.GateUpdate, new EventUpdateArgs(obj.Describe(), "", "Event: "+Describe()), null, false));
                            return true;
                        }
                    }
                    if (HadToWait)                                  // Clear out gate list once done
                        CommonEvents.Processor.AddTask(new TaskEvent(obj, CommonEvents.GateUpdate, new EventUpdateArgs(obj.Describe(), "", "Event: "+Describe()), null, false));
                }

                if (LogThis)
                    CommonEvents.DebugLog(obj, "Processing Task, obj: " + obj.Describe() + ", Event: " + Describe() + ((Args != null) ? ", Args: " + Args.Describe() : ""));

                if (ProcessOnUIThread)
                {
                    CommonEvents.uiFactory.StartNew(() => Event(obj, this, (TArgs) Args));
                                                                    // Make this happen on the UI thread now that the gate checking and waiting is over
                }
                else if (Event != null)
                {
                    Event(obj, this, (TArgs) Args);
                }
                else
                {
                    log.Debug("No Subscribers for event:" + Name);
                }

                return false;
            }
        }
    }
}
