using Common.Events;
using System;
using System.Collections.Concurrent;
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

        public override bool OnEvent(IDescribe Sender, BaseArgs _Args, bool LogThis, bool AlwaysProcess)
        {
            var Args = _Args as TArgs;
            if (_Args != null)
            {
                var t = _Args.GetType();
                if (_Args.GetType() != typeof(TArgs))
                {
                    var s = $"Event {Describe()} defined with {typeof(TArgs).Name}, but {_Args.GetType().Name} was supplied by {Sender.Describe()}";
                    Logger.WriteError(s);
                    CommonEvents.Processor.AddTask(new TaskEvent(Sender, CommonEvents.HseEvent,
                                                                 new HseEventArgs(ErrorSeverity.Critical, (uint)ErrorCodes.EventTypeMismatch, ModelNames.Common, s)));
                    throw new Exception(s);
                }
            }

            CancellingEvent = false;

            if (GateSubscribers.Count > 0)                          // Only process gates if someone signed up to gate this event
            {
                CloseGates();
                if (LogThis)
                    CommonEvents.DebugLog(Sender, "Gate request: " + Describe() + ((Args != null) ? ", Args: " + Args.Describe() : "") + ", Gate List: " + GateList);

                ProcessSubscribers(GateSubscribers, Sender, Args, LogThis);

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

            if (Subscribers.Count <= 0)                             // No need to do anything if no subscribers
            {
                if (LogThis)
                    CommonEvents.DebugLog(Sender, "No subscribers for Task: " + Describe());
            }
            else
            {
                if (LogThis)
                    CommonEvents.DebugLog(Sender, $"Processing Event: {Describe()}" + ((Args != null) ? ", Args: " + Args.Describe() : ""));

                if (ProcessOnUIThread)                              // Make this happen on the UI thread now that the gate checking and waiting is over
                {
                    CommonEvents.uiFactory.StartNew(() =>
                    {
                        ProcessSubscribers(Subscribers, Sender, Args, LogThis);
                    });                                   
                }
                else
                {
                    ProcessSubscribers(Subscribers, Sender, Args, LogThis);
                }
            }

            return false;
        }

        private void ProcessSubscribers(List<GatedEventHandler<TArgs>> Subscribers, IDescribe Sender, TArgs Args, bool LogThis)
        {
            var s = $"Processing: {Describe()}";
            if (LogThis)
                Logger.WriteDebug($"{s}, Subscribers: {Subscribers.Count}");
            var IgnoredExceptions = new ConcurrentQueue<Exception>();
            var results = Parallel.ForEach(Subscribers, d =>
            {
                try
                {
                    if (LogThis)
                    {
                        IDescribe SubscriberDescriptor = d.Target as IDescribe;
                        if (SubscriberDescriptor != null)
                        {
                            Logger.WriteDebug($"Subscriber: {SubscriberDescriptor.Describe()}, {s}");
                        }
                        else
                        {
                            Logger.WriteDebug($"Subscriber: (not describable), {s}");
                        }
                    }

                    d.Invoke(Sender, this, Args);
                }
                catch (Exception e)
                {
                    IgnoredExceptions.Enqueue(e);
                }
            });

            if (IgnoredExceptions.Count > 0)
                throw new AggregateException(IgnoredExceptions);
        }    
    }
}
