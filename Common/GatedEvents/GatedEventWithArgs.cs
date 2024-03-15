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
            lock (GateSubscribers)
            {
                RegisterEventGateObject(obj);
                GateSubscribers.Add(Handler);
            }
        }

        public bool OnEvent(IDescribe Sender, TArgs Args, bool LogThis, bool AlwaysProcess)
        {
            CancellingEvent = false;

            if (GateSubscribers.Count > 0)                          // Only process gates if someone signed up to gate this event
            {
                CloseGates();
                if (LogThis)
                    CommonEvents.DebugLog(Sender, $"{Describe()}, sender: {Sender.Describe()}, Gate request, List: {GateList}");

                ProcessSubscribers(GateSubscribers, Sender, Args, LogThis);

                //bdcbool HadToWait = false;
                while (!(GateOpen || TerminateFlag || CancellingEvent))
                {
                    //bdcHadToWait = true;
                    Logger.WriteDebug($"Event {Describe()} Gates: {GateList}");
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
                    CommonEvents.DebugLog(Sender, $"{Describe()}, Sender: {Sender.Describe()}, No subscribers for Task");
            }
            else
            {
                if (LogThis)
                    CommonEvents.DebugLog(Sender, $"{Describe()}, Sender: {Sender.Describe()}" + ((Args != null) ? ", Args: " + Args.Describe() : ""));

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

            return CancellingEvent;                                 // May have been cancelled during event handler (which will cancel any linked events)
        }

        private void ProcessSubscribers(List<GatedEventHandler<TArgs>> Subscribers, IDescribe Sender, TArgs Args, bool LogThis)
        {
            var s = Describe();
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
                            Logger.WriteDebug($"{s}, Subscriber: {SubscriberDescriptor.Describe()}, Processing");
                        }
                        else
                        {
                            Logger.WriteDebug($"{s}, Subscriber: (not describable), Processing");
                        }
                    }

                    d.Invoke(Sender, this, Args);
                }
                catch (Exception e)
                {
                    Logger.WriteError($"Exception processing event {Name}, {e}");
                    IgnoredExceptions.Enqueue(e);
                }
            });

            if (IgnoredExceptions.Count > 0)
                throw new AggregateException(IgnoredExceptions);
        }
    }
}
