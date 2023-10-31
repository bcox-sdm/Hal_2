using Common.Events;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Common.GatedEvents
{
    /// <summary>
    /// EventHandler - Method that will handle an event
    /// </summary>
    /// <typeparam name="TArgs"></typeparam>
    /// <param name="sender"></param>
    /// <param name="ThisEvent"></param>
    /// <param name="e"></param>
    public delegate void GatedEventHandler<TArgs>(IDescribe sender, GatedEventWithArgs<TArgs> ThisEvent, TArgs e) where TArgs : class, IDescribe;

    public class GatedEventWithArgs<TArgs> : GatedEventBase where TArgs : class, IDescribe
    {
        public GatedEventWithArgs(string Name, bool ProcessOnUIThread) : base(Name, ProcessOnUIThread)
        {
        }

        public GatedEventWithArgs(string Name) : base(Name, false)
        {
        }

        public List<GatedEventHandler<TArgs>> Subscribers = new List<GatedEventHandler<TArgs>>();
        private List<GatedEventHandler<TArgs>> GateSubscribers = new List<GatedEventHandler<TArgs>>();

        public void RegisterEventGate(IDescribe obj, GatedEventHandler<TArgs> Handler)
        {
            RegisterEventGateObject(obj);
            GateSubscribers.Add(Handler);
        }

        public override bool OnEvent(IDescribe obj, BaseArgs _Args, bool LogThis, bool AlwaysProcess)
        {
            var Args = _Args as TArgs;
            CancellingEvent = false;
            if (GateSubscribers != null)                                       // Only process gates if someone signed up to gate this event
            {
                CloseGates();
                if (LogThis)
                    CommonEvents.DebugLog(obj, "Gate request: " + Describe() + ((Args != null) ? ", Args: " + Args.Describe() : "") + ", Gate List: " + GateList);
                var results = Parallel.ForEach(GateSubscribers, d => { d.Invoke(obj, this, Args); });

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
                Logger.WriteDebug($"OnEvent, Event: {Name}, CancellingEvent: {CancellingEvent}");
                if (!AlwaysProcess)
                    return true;
            }

            if (Subscribers == null)                                      // No need to do anything if no subscribers
            {
                if (LogThis)
                    CommonEvents.DebugLog(obj, "No subscribers for Task: " + Describe());
            }
            else
            {
                if (LogThis)
                    CommonEvents.DebugLog(obj, $"Processing Task, obj: {obj.Describe()}, Event: {Describe()}" + ((Args != null) ? ", Args: " + Args.Describe() : ""));

                if (ProcessOnUIThread)                              // Make this happen on the UI thread now that the gate checking and waiting is over
                {
                    CommonEvents.uiFactory.StartNew(() =>
                    {
                        var results = Parallel.ForEach(Subscribers, d => { d.Invoke(obj, this, Args); });
                    });                                   
                }
                else
                {
                    var results= Parallel.ForEach(Subscribers, d => { d.Invoke(obj, this, Args); });
                }
            }

            return false;
        }

    }
}
