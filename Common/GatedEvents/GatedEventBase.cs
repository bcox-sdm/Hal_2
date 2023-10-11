using Common.Events;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Common.GatedEvents
{
    /// <summary>
    /// IDescribe
    /// 
    /// Used to describe each event when logged or displayed during debugging
    /// </summary>
    public interface IDescribe
    {
        void Log(string message);
        String Describe(string Preface = "");
    }

    /// <summary>
    /// EventHandler - Method that will handle an event
    /// </summary>
    /// <typeparam name="TEventArgs"></typeparam>
    /// <param name="sender"></param>
    /// <param name="ThisEvent"></param>
    /// <param name="e"></param>
    public delegate void GatedEventHandler<TEventArgs>(IDescribe sender, GatedEventBase ThisEvent, TEventArgs e);

    /* ********************************************************************************************
    
        Class GatedEvent - Handle an event that needs its release gated by multiple entities
    
     
     
       For example, an event like PrintLineEvent might need the video entity to ok that it has loaded to print, the film feed entity is done feeding, the gimbal entity has loaded its info, etc.
    */
    /// <example>
    ///    If no arguments are needed for the event, declare an instance of GatedEvent and use it:
    ///     <code>
    ///            GatedEvent PrintLineEvent = new GatedEvent("BeginJob");
    ///     </code>
    ///					Each gated event will have an english name and an enum for identification to the user and to the program internals
    ///    or if arguments are needed, declare or reuse a class to contain the event argument:
    ///     <code>
    ///            public class AdvanceFilmArgs : EventArgs
    ///            {
    ///                public readonly int NoLines;
    ///                
    ///                public AdvanceFilmArgs(int _NoLines)
    ///                {
    ///                    NoLines = _NoLines;
    ///                }
    ///            }
    ///     </code>
    ///     Once that is done, decelare the event instance:
    ///     <code>
    ///         ArgEvent<AdvanceFilmArgs>	AdvanceFilm = new ArgEvent<AdvanceFilmArgs>("AdvanceFilm");
    ///     </code>
    ///     
    /// </example>
    /// <remarks>
    /// To subscribe to the gated event, use normal syntax:
    ///     <code>
    ///         AdvanceFilm.Event += StateMachine;
    ///     </code>
    /// 
    /// To add an entity that wants to gate this event, call the RegisterEventGate method:
    ///            PrintLineEvent.RegisterEventGate(this, GateHandler);
    /// 
    /// A gated event will call each registered object's GateHandler routine once prior to issuing an event.  The object must respond by calling the release event method 
    /// as soon as it is ok to fire the event:
    /// 
    ///     <code>
    ///            PrintLineEvent.ReleaseEvent(this);
    ///     </code>
    /// 
    /// Both the Event handler and the Gate handler are declared the same in the subscribing module:
    /// 
    ///     <code>
    ///             public void StateMachine(Object Sender, GatedEventBase ThisEvent, EventArgs Args)
    ///             {
    ///					if (ThisEvent == InitComplete)
    ///					{
    ///						State = ReadyToPrint;
    ///					}
    ///				}
    ///     </code>
    ///     and
    ///     <code>
    ///             public void GateHandler(Object Sender, GatedEventBase ThisEvent, EventArgs Args)
    ///             {
    ///					if (ThisEvent == PrintRight && State == ReadyToPrint)
    ///					{
    ///				        ThisEvent.ReleaseEvent(this);
    ///					}
    ///				}
    ///     </code>
    ///     
    /// The TaskHandler handles the event queueing and dispatching process, so each module doesn't have to do anything else.  Some details on this process:
    /// 
    /// When the TaskHandler wants to fire the event, it calls the OnEvent method:
    ///              PrintLineEvent.OnEvent(this);
    ///                  ...
    /// or   
    ///              LineFeedEvent.OnEvent(this, new LineFeedEvent.LineFeedArgs(1));
    ///                  ...
    /// If the event is still gated, the event processor thread will block on a WaitHandle until ReleaseEvent() is called.  This will signal the WaitHandle to check again.
    ///  
    /// Note that when OnEvent() is called, it closes the gates prior to firing the actual event.  Each new event call requires a series of new ReleaseGate() calls.
    /// Note that no polling of individual entities is required to see if they are ready.
    ///  
    /// </remarks>
    /// 
    /// <summary>
    /// Class GatedEventBase - Handle an event that needs its release gated by multiple entities
    /// </summary>
    abstract public class GatedEventBase : IDescribe, IDisposable
    {
        protected enum ErrorCodes
        {
            PlaceHolder = 14000,
            EventTypeMismatch = 14001,
        }

        private class ControlListEntry
        {
            public IDescribe obj;
            public bool HoldEvent;

            public ControlListEntry(IDescribe _obj)
            {
                obj = _obj;
                HoldEvent = true;
            }
        }

        protected string _Name;
        public string Name { get { return _Name; } protected set { _Name = value; } }

        public bool ProcessOnUIThread;   
        protected bool TerminateFlag = false;        
        protected AutoResetEvent WaitingForGate = new AutoResetEvent(false);
        private List<ControlListEntry> ControlList = new List<ControlListEntry>();

        protected static Dictionary<gEventID, GatedEventBase> EventList = new Dictionary<gEventID, GatedEventBase>();

        /// <summary>
        /// Event Base class
        /// </summary>
        /// <param name="_eEvent">Enum representing event type</param>
        /// <param name="_ProcessOnUIThread">True if to process on the GUI Thread, false if on any thread</param>
        public GatedEventBase(string Name, bool ProcessOnUIThread)
        {
            this.Name = Name;
            this.ProcessOnUIThread = ProcessOnUIThread;
            CloseGates();
        }
        
        public bool GateOpen
        {
            get 
            {
                bool CanFire = true;
                foreach (ControlListEntry Entry in ControlList)     // We could use something like: return !ControlList.Exists((ControlListEntry Entry) => Entry.HoldEvent == true);, but we would lose the ability to find what is gating for debugging
                {
                    if (Entry.HoldEvent)
                    {
                        //log.Debug("Gate imposed by:" + Entry.obj.ToString());
                        CanFire = false;
                    }
                }
                return CanFire;
            }
        }

        private bool Processing = false;
        public bool CanProcess()
        {
            lock (this)
            {
//bdc                System.Diagnostics.Debug.WriteLine($"CanProcess, Event: {this.Name}, CancellingEvent: {CancellingEvent}, Processing: {Processing}");
                if (Processing || CancellingEvent)
                    return false;
                Processing = true;
                return true;
            }
        }

        public void EndProcessing()
        {
            Processing = false;
            CancellingEvent = false;
        }

        /// <summary>
        /// Process this event
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="Args"></param>
        /// <param name="LogThis"></param>
        /// <returns>true if event cancelled, false if processed successfully</returns>
        public abstract bool OnEvent(IDescribe obj, IDescribe Args, bool LogThis, bool AlwaysProcess);

        /// <summary>
        /// Release an event for processing
        /// 
        /// Note:  This routine must be called from within a gate handler or it may be ignored, for example: PrintLineEvent.ReleaseEvent(this);
        /// 
        /// </summary>
        /// <param name="Requester"></param>
        public void ReleaseEvent(IDescribe _obj)
        {
            CommonEvents.DebugLog(_obj, "Gate release: " + Describe());
            foreach (ControlListEntry Entry in ControlList)
            {
                if (Entry.obj == _obj)
                {
                    Entry.HoldEvent = false;
                    if (WaitingForGate != null)                     // Allow thread waiting for gate to proceed
                        WaitingForGate.Set();
                    return; 
                }
            }
        }

        public bool CancellingEvent;
        /// <summary>
        /// Cancel an event
        /// 
        /// Notes:  
        ///     1) This routine must be called from within a gate handler or it may be ignored, for example: PrintLineEvent.CancelEvent(this);
        ///     2) Cancelling an event will cancel this event and all events in linked tasks unless the task AlwaysProcess flag is set.
        /// 
        /// </summary>
        /// <param name="Requester"></param>
        public void CancelEvent(IDescribe Requester)
        {
            lock (this)
            {
                if (Processing)
                {
                    CancellingEvent = true;
                    WaitingForGate.Set();
                    CommonEvents.DebugLog(Requester, $"Event: {Describe()} cancelled");
                }
                else
                    CommonEvents.DebugLog(Requester, $"Can't cancel event {Describe()} if not processing");
            }
        }

        /// <summary>
        /// To add an entity that wants to gate this event, call the RegisterEventGate method:
        ///            PrintLineEvent.RegisterEventGate(this);
        /// </summary>
        public void RegisterEventGateObject(IDescribe obj)
        {
            ControlList.Add(new ControlListEntry(obj));
        }

        static public void Subscribe<TArgs>(gEventID key, GatedEventHandler<TArgs> handler, [CallerMemberName] string MethodName = "(unknown)")
        {
            if (EventList.TryGetValue(key, out GatedEventBase EventInList))
            {
                var ThisEvent = EventInList as GatedEventWithArgs<TArgs>;
                if (ThisEvent == null)
                {
                    string s = $"EventFound: {ThisEvent.Describe()}, does not match type expected: {typeof(GatedEventWithArgs<TArgs>).Name}, called from {MethodName}";
                    Logger.WriteDebug(s);
                    CommonEvents.Processor.AddTask(new TaskEvent(ThisEvent, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.EventTypeMismatch, ModelNames.Common, s)));
                }
                else
                {
                    ThisEvent.Event += handler;
                }
            }
            else
            {
                var NewEvent = new GatedEventWithArgs<TArgs>(key.ToString());
                EventList.Add(key, NewEvent);
                NewEvent.Event += handler;
            }
        }

        static public GatedEventWithArgs<TArgs> LookUpEvent<TArgs>(gEventID key, [CallerMemberName] string MethodName = "(unknown)")
        {
            if (EventList.TryGetValue(key, out GatedEventBase EventInList))
            {
                var ThisEvent = EventInList as GatedEventWithArgs<TArgs>;
                if (ThisEvent == null)
                {
                    string s = $"EventFound: {ThisEvent.Describe()}, does not match type expected: {typeof(GatedEventWithArgs<TArgs>).Name}, called from {MethodName}";
                    Logger.WriteDebug(s);
                    CommonEvents.Processor.AddTask(new TaskEvent(ThisEvent, CommonEvents.HseEvent, new HseEventArgs(ErrorSeverity.NonCritical, (uint)ErrorCodes.EventTypeMismatch, ModelNames.Common, s)));
                }

                return ThisEvent;
            }
            else
            {
                var NewEvent = new GatedEventWithArgs<TArgs>(key.ToString());
                EventList.Add(key, NewEvent);
                return NewEvent;
            }
        }

        protected void CloseGates()
        {
            WaitingForGate.Reset();                                 // Wait next time
            foreach (ControlListEntry Entry in ControlList)
                Entry.HoldEvent = true;
        }

        protected string GateList
        {
            get
            {
                string s = "";
                foreach (ControlListEntry Entry in ControlList)
                {
                    if (Entry.HoldEvent)
                        s += ", " + Entry.obj.Describe();
                }
                return (s.Length > 2 ? s.Substring(2) : "");
            }
        }

        public virtual void QueueUp(IDescribe Sender, BaseArgs Args)
        {
            CommonEvents.Processor.AddTask(new TaskEvent(Sender, this, Args));
        }

        public void Terminate()
        {
            TerminateFlag = true;
            WaitingForGate.Set();                                   // Allow any threads waiting on gates to proceed and terminate
        }

        #region IDescribe

        public void Log(string message)
        {
            Logger.WriteDebug(message);
        }

        /// <summary>
        /// return a string describing this model
        /// </summary>
        /// <param name="Preface"></param>
        /// <returns></returns>
        public string Describe(string Preface = "") { return $"{Preface}GatedEventBase"; }

        #endregion

        public void Dispose()
        {
            Dispose(true);
        }

        protected virtual void Dispose(bool Disposing)
        {
            if (Disposing)
            {
                ControlList.Clear();
                WaitingForGate.Dispose();
            }
        }
    }

}
