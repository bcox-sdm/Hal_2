//using System;
using System.Collections.Generic;

using Common.GatedEvents;

using ErrorEventArgs = Common.Events.ErrorEventArgs;

namespace Common.Events
{
    /// <summary>
    /// IOPointEvents - With and Without Arguments
    /// 
    /// This class is used to declare a special kind of GatedEvent that corresponds one-to-one with an I/O point
    /// When an instance of this event class is declared, it is added to a dictionary (IOPointEvents) that is used to look up each 
    /// I/O point as it is read in on the configuration file.  The IOPointName declared with the Event must be the same as the I/O point name
    /// in the config file. When the value of I/O point changes at the device, the event is raised to all who have subscribed to the IOPointEvent Gated Event.
    /// In this way, the I/O point location and/or the module that processes the I/O point are independent from modules that depend on its value.  
    /// Either can be changed and all who depend on the I/O point value do not need to know.
    /// 
    /// The reverse is true for DigitalOutputs.  A correspondance is kept so that any event that is supposed to actuate an digital output or change the value
    /// of an AnalogOutput is mapped to the I/O point that is to effect the change.
    /// 
    /// Declare the argument as required to convey the data from the I/O point.
    /// </summary>
    /// <typeparam name="TArgs"></typeparam>
    public class IOPointEventWithArgs<TArgs> : GatedEventWithArgs<TArgs>, IOPointEventBase
    {
        public string IOPointName { get; protected set; }
        public int IOPointIdx { get; set; }
        public bool InitialValueSent { get; set; }                              // Set to true after initial value event sent

        public IOPointEventWithArgs(string PointName) : base(PointName, false)  // IOPointEvents are never processed on the GUI thread
        {
            IOPointName = PointName;
            IOPointIdx = -1;                                                    // No IO point associated with this event as of yet
            IOPointEvent.IOPointEvents.Add(IOPointName, this);
            InitialValueSent = false;
        }

        #region Subscribe Unsubscribe Functions
        public void Subscribe(EventHandler<BoolArgs> Subscriber, bool Subscribe = true)
        {
            EventHandler<TArgs> handler = Subscriber as EventHandler<TArgs>;
            if (handler != null)
            {
                if (Subscribe)
                    Event += handler;
                else
                    Event -= handler;
            }
        }
        public void Subscribe(EventHandler<DoubleArgs> Subscriber, bool Subscribe = true)
        {
            EventHandler<TArgs> handler = Subscriber as EventHandler<TArgs>;
            if (handler != null)
            {
                if (Subscribe)
                    Event += handler;
                else
                    Event -= handler;
            }
        }
        public void Subscribe(EventHandler<DigitalOutArgs> Subscriber, bool Subscribe = true)
        {
            EventHandler<TArgs> handler = Subscriber as EventHandler<TArgs>;
            if (handler != null)
            {
                if (Subscribe)
                    Event += handler;
                else
                    Event -= handler;
            }
        }
        public void Subscribe(EventHandler<AnalogOutArgs> Subscriber, bool Subscribe = true)
        {
            EventHandler<TArgs> handler = Subscriber as EventHandler<TArgs>;
            if (handler != null)
            {
                if (Subscribe)
                    Event += handler;
                else
                    Event -= handler;
            }
        }
        #endregion
    }

    public class IOPointEvent : IOPointEventWithArgs<System.EventArgs>
    {
        public static Dictionary<string, IOPointEventBase> IOPointEvents = new Dictionary<string, IOPointEventBase>();
                                        // Used to look up events corresponding to each I/O point
        public IOPointEvent(string _PointName) : base(_PointName) {}
    }

    public interface IOPointEventBase                                                       // Used to have a common IOEvent ancestor for all argument types
    {
        string IOPointName { get; }
        int IOPointIdx { get; set; }
        bool InitialValueSent { get; set; }                                                 // Set to true after initial value event sent
        void Subscribe(EventHandler<BoolArgs> Subscriber, bool Subscribe = true);           // Digital input
        void Subscribe(EventHandler<DigitalOutArgs> Subscriber, bool Subscribe = true);     // Digital output
        void Subscribe(EventHandler<DoubleArgs> Subscriber, bool Subscribe = true);         // Analog input
        void Subscribe(EventHandler<AnalogOutArgs> Subscriber, bool Subscribe = true);      // Analog Output
    }
}
